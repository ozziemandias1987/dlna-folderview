const guid = '72aab0ae-7dbf-444b-8af0-822a0e074e52';
const copy = {
 pl: {mediaHint:'Wyłączenie zdjęć nie ukrywa filmów z tego samego albumu. Aby ukryć całą bibliotekę, odbierz do niej dostęp kontu używanemu przez DLNA.',experimental:'Funkcje eksperymentalne',audio:'Pokaż utwory muzyczne',photos:'Pokaż zdjęcia',view:'Widok folderów',hide:'Ukryj rozszerzenia plików wideo',preview:'Przykład tytułu DLNA',note:'Niektóre telewizory mogą samodzielnie dodać rozszerzenie.',access:'Dostęp do bibliotek',user:'Domyślny użytkownik',none:'Brak konta',warning:'Urządzenia w sieci mogą przeglądać te biblioteki bez logowania. Konto z profilu urządzenia ma pierwszeństwo. Wybierz aktywne konto bez uprawnień administratora. Bez prawidłowego konta lista będzie pusta.',net:'Wykrywanie urządzeń i SSDP',play:'Włącz funkcję Play To',discover:'Odstęp między wyszukiwaniami urządzeń (s)',blast:'Wysyłaj komunikaty SSDP alive',interval:'Odstęp między komunikatami (s)',match:'Wysyłaj tylko do pasującego hosta',save:'Zapisz',cancel:'Anuluj',load:'Wczytywanie ustawień…',fail:'Nie udało się odczytać ustawień. Otwórz panel ponownie.',saving:'Zapisywanie…',saved:'Zapisano ustawienia.',error:'Zapis nie powiódł się. Sprawdź połączenie z serwerem.',missing:'Konto niedostępne'},
 en: {mediaHint:'Turning off photos leaves videos in the same album visible. To hide an entire library, revoke access for the account used by DLNA.',experimental:'Experimental features',audio:'Show audio tracks',photos:'Show photos',view:'Folder view',hide:'Hide video file extensions',preview:'Sample DLNA title',note:'Some TVs may add the extension themselves.',access:'Library access',user:'Default user',none:'No account',warning:'Network devices can browse these libraries without signing in. The device profile takes precedence. Choose an active non-admin account. Without a valid account the listing is empty.',net:'Device discovery and SSDP',play:'Enable Play To',discover:'Device discovery interval (s)',blast:'Send SSDP alive messages',interval:'Alive message interval (s)',match:'Send only to matched host',save:'Save',cancel:'Cancel',load:'Loading settings…',fail:'Could not load settings. Reopen this page.',saving:'Saving…',saved:'Settings saved.',error:'Could not save. Check the server connection.',missing:'Unavailable account'}
};
const flags = ['HideFileExtensions','ShowAudio','ShowPhotos','EnablePlayTo','BlastAliveMessages','SendOnlyMatchedHost'];
const intervals = ['ClientDiscoveryIntervalSeconds','AliveMessageIntervalSeconds'];
const normalize = id => String(id || '').replace(/-/g,'').toLowerCase();
export default function(view) {
 const form=view.querySelector('#dlnaForm');
 const el=id=>form.querySelector('#'+id);
 const fields=form.querySelector('fieldset'), lang=el('fvLang'), users=el('DefaultUserId');
 let status='load', ready=false;
 lang.value=(document.documentElement.lang || navigator.language || '').toLowerCase().startsWith('pl')?'pl':'en';
 try { const pref=localStorage.getItem('folderview.lang'); if(['pl','en'].includes(pref)) lang.value=pref; } catch {}
 function message(key){status=key; el('fvStatus').textContent=copy[lang.value][key] || '';}
 function render(){
   const dict=copy[lang.value];
   form.lang=lang.value;
   form.querySelectorAll('[data-fv]').forEach(n=>n.textContent=dict[n.dataset.fv]);
   for(const opt of users.options) if(opt.dataset.label) opt.textContent=dict[opt.dataset.label];
   message(status);
 }
 function example(){el('fvExample').textContent='001.Atlas.2025'+(el('HideFileExtensions').checked?'':'.mkv');}
 lang.onchange=()=>{try{localStorage.setItem('folderview.lang',lang.value);}catch{} render();};
 el('HideFileExtensions').onchange=example;
 fields.oninput=()=>message('');
 el('fvCancel').onclick=()=>history.back();
 form.addEventListener('invalid',e=>{const group=e.target.closest('details'); if(group) group.open=true;},true);
 form.onsubmit=async e=>{
   e.preventDefault();
   if(!ready || fields.disabled || !form.reportValidity()) return;
   fields.disabled=true; message('saving');
   try {
     const next=await ApiClient.getPluginConfiguration(guid);
     for(const key of flags) next[key]=el(key).checked;
     for(const key of intervals) next[key]=el(key).valueAsNumber;
     next.DefaultUserId=users.value || null;
     await ApiClient.updatePluginConfiguration(guid,next);
     message('saved');
   } catch {message('error');}
   finally {fields.disabled=false;}
 };
 async function load(){
   try{
     const [config,list]=await Promise.all([ApiClient.getPluginConfiguration(guid),ApiClient.getUsers()]);
     for(const key of flags) el(key).checked=config[key]===true;
     for(const key of intervals) el(key).value=config[key]??(key===intervals[0]?60:180);
     users.replaceChildren(new Option('',''));
     users.options[0].dataset.label='none';
     for(const u of list){
       const opt=new Option(u.Name,u.Id);
       opt.disabled=!!(u.Policy?.IsAdministrator || u.Policy?.IsDisabled);
       users.add(opt);
     }
     const id=config.DefaultUserId || '';
     const match=Array.from(users.options).find(o=>normalize(o.value)===normalize(id));
     if(!match){const opt=new Option('',id);opt.dataset.label='missing';users.add(opt);}
     users.value=match?match.value:id;
     example(); message(''); render(); ready=true; fields.disabled=false;
   }catch{message('fail');}
 }
 render(); load();
}
