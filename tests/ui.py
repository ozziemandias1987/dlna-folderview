"""Run from source root with Python Playwright and a local chromium executable."""
from pathlib import Path
import os
from playwright.sync_api import sync_playwright
base=Path('src/Jellyfin.Plugin.Dlna/Configuration')
html=(base/'config.html').read_text()
js=(base/'config.js').read_text().replace('export default function(view)','function mount(view)')
mock="""let cfg={DefaultUserId:'AB-CD',EnablePlayTo:true,HideFileExtensions:false,ClientDiscoveryIntervalSeconds:60,AliveMessageIntervalSeconds:180,BlastAliveMessages:true,SendOnlyMatchedHost:true,other:7};
const ApiClient={getPluginConfiguration:async()=>({...cfg}),getUsers:async()=>[{Name:'dlna',Id:'abcd'},{Name:'admin',Id:'ee',Policy:{IsAdministrator:true}}],updatePluginConfiguration:async(_,next)=>{cfg=next;}};"""
def demo(lang):
 return html.replace('lang="en"',f'lang="{lang}"').replace('</body>', '''<style>body{background:#12161e;color:#eef6fa;font:16px/1.4 Arial,sans-serif;color-scheme:dark}input{accent-color:#60eadf}h2{font-size:20px;margin-top:24px}summary{color:#60eadf}</style><script>'''+mock+js+'\nmount(document);</script></body>')
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=os.getenv('CHROMIUM_PATH'))
 for width,lang in [(920,'pl'),(370,'en')]:
  p=b.new_page(viewport=dict(width=width,height=820),locale=lang)
  p.set_content(demo(lang))
  p.wait_for_selector('fieldset:enabled')
  assert p.input_value('#DefaultUserId')=='abcd'
  assert p.locator('#DefaultUserId option').last.evaluate('o=>o.disabled')
  assert p.input_value('#fvLang')==lang
  assert p.evaluate('document.documentElement.scrollWidth <= innerWidth')
  p.screenshot(path=f'../preview-{lang}.png',full_page=True)
  assert not p.is_checked('#ShowAudio') and not p.is_checked('#ShowPhotos')
  assert ('Wyłączenie zdjęć' if lang == 'pl' else 'Turning off photos') in p.inner_text('[data-fv=mediaHint]')
  p.click('button[type=submit]')
  assert p.evaluate('cfg.ShowAudio === false && cfg.ShowPhotos === false')
  p.check('#ShowAudio')
  p.check('#HideFileExtensions')
  assert p.inner_text('#fvExample')=='001.Atlas.2025'
  p.select_option('#fvLang','en')
  p.click('button[type=submit]')
  assert p.evaluate('cfg.HideFileExtensions && cfg.other===7 && cfg.AliveMessageIntervalSeconds===180')
  assert p.evaluate('cfg.ShowAudio === true && cfg.ShowPhotos === false')
  p.uncheck('#ShowAudio')
  p.check('#ShowPhotos')
  p.click('button[type=submit]')
  assert p.evaluate('cfg.ShowAudio === false && cfg.ShowPhotos === true')
  p.check('#ShowAudio')
  p.click('button[type=submit]')
  assert p.evaluate('cfg.ShowAudio === true && cfg.ShowPhotos === true')
  assert p.inner_text('#fvStatus')=='Settings saved.'
  p.evaluate("() => {ApiClient.updatePluginConfiguration=async()=>{throw Error()}}")
  p.click('button[type=submit]')
  assert 'Could not save' in p.inner_text('#fvStatus')
  p.click('summary')
  p.fill('#AliveMessageIntervalSeconds','0')
  assert not p.evaluate('document.querySelector("form").checkValidity()')
  print('PASS: settings',width,lang)
 b.close()
