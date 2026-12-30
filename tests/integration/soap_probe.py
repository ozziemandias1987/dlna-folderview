#!/usr/bin/env python3
"""Read-only DLNA SOAP acceptance probe; run against an isolated test server only."""
import argparse
import json
import urllib.parse
import urllib.request
import urllib.error
import xml.etree.ElementTree as ET

SOAP = "http://schemas.xmlsoap.org/soap/envelope/"
CD = "urn:schemas-upnp-org:service:ContentDirectory:1"
DC = "http://purl.org/dc/elements/1.1/"
DIDL = "urn:schemas-upnp-org:metadata-1-0/DIDL-Lite/"

p = argparse.ArgumentParser()
p.add_argument("description_url", help="URL from SSDP LOCATION in isolated lab")
p.add_argument("--expected", required=True, help="JSON mapping relative directory to sorted child names")
p.add_argument("--confirm-isolated", action="store_true", required=True)
p.add_argument("--user-agent", default="SEC_HHP_[TV] Samsung")
args = p.parse_args()
url = urllib.parse.urlsplit(args.description_url)
assert url.scheme == "http" and url.hostname, "Use lab HTTP endpoint"
# Do not follow redirects to a different server.
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, *a, **kw):
        return None
opener = urllib.request.build_opener(urllib.request.ProxyHandler({}), NoRedirect())
def request(target, data=None, headers=None):
    assert urllib.parse.urlsplit(target).netloc == url.netloc, "Unexpected host"
    req = urllib.request.Request(target, data=data, headers={"User-Agent":args.user_agent, **(headers or {})})
    with opener.open(req, timeout=30) as resp:
        return ET.fromstring(resp.read())

desc = request(args.description_url)
service = next(x for x in desc.findall(".//{*}service") if x.findtext("{*}serviceType") == CD)
control = urllib.parse.urljoin(args.description_url, service.findtext("{*}controlURL"))

def soap(action, **params):
    envelope = ET.Element(f"{{{SOAP}}}Envelope")
    body = ET.SubElement(envelope, f"{{{SOAP}}}Body")
    op = ET.SubElement(body, f"{{{CD}}}{action}")
    for key, value in params.items():
        ET.SubElement(op, key).text = str(value)
    return request(control, ET.tostring(envelope, encoding="utf-8", xml_declaration=True),
                   {"Content-Type":"text/xml; charset=utf-8", "SOAPAction":f'"{CD}#{action}"'})

def browse(oid, start=0, count=3, flag="BrowseDirectChildren"):
    resp = soap("Browse", ObjectID=oid, BrowseFlag=flag, Filter="*", StartingIndex=start,
                RequestedCount=count, SortCriteria="+dc:title")
    result = ET.fromstring(resp.findtext(".//{*}Result"))
    entries = list(result)
    n = int(resp.findtext(".//{*}NumberReturned"))
    total = int(resp.findtext(".//{*}TotalMatches"))
    assert n == len(entries), (oid, n, len(entries))
    return entries, total

expected = json.load(open(args.expected, encoding="utf-8"))
visited = set()
def walk(oid, path):
    assert oid not in visited, ("cycle/duplicate directory id", path)
    visited.add(oid)
    entries, total = browse(oid)
    while len(entries) < total:
        more, next_total = browse(oid, len(entries))
        assert more and next_total == total, ("unstable page", path)
        entries.extend(more)
    assert len(entries) == total
    ids = [e.attrib["id"] for e in entries]
    assert len(set(ids)) == len(ids), ("duplicate id", path)
    assert all(e.attrib["parentID"] == oid for e in entries), ("parentID", path)
    names = [e.findtext(f"{{{DC}}}title") for e in entries]
    assert path in expected, ("unexpected directory", path)
    assert names == expected[path], (path, names, expected[path])
    for entry, name in zip(entries, names):
        child_id = entry.attrib["id"]
        metadata, count = browse(child_id, flag="BrowseMetadata")
        assert count == len(metadata) == 1
        assert metadata[0].attrib["id"] == child_id
        assert metadata[0].attrib["parentID"] == oid
        assert metadata[0].findtext(f"{{{DC}}}title") == name
        if entry.tag == f"{{{DIDL}}}container":
            child = f"{path}/{name}".strip("/")
            assert int(entry.attrib["childCount"]) == len(expected[child]), ("childCount", child)
            walk(child_id, child)
        else:
            assert entry.findall(f"{{{DIDL}}}res"), ("no playable resource", path, name)
    print("PASS:", path or "/", total, "entries")
walk("0", "")
assert len(visited) == len(expected)
for invalid in ("genres_00000000000000000000000000000000", "00000000000000000000000000000000"):
    try:
        response = soap("Browse", ObjectID=invalid, BrowseFlag="BrowseDirectChildren",
                        Filter="*", StartingIndex=0, RequestedCount=1, SortCriteria="")
    except urllib.error.HTTPError as error:
        response = ET.fromstring(error.read())
    assert response.find(f".//{{{SOAP}}}Fault") is not None, "Invalid id unexpectedly accepted"
    assert response.findtext(".//{*}errorCode") == "401", "Unexpected fault"
print("PASS: malformed/virtual IDs rejected")
assert not soap("GetSearchCapabilities").findtext(".//{*}SearchCaps")
assert not soap("GetSortCapabilities").findtext(".//{*}SortCaps")
print("PASS: no alternative search/sort capabilities")
