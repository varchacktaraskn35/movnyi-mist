import { useEffect, useMemo, useState } from 'react';
import {
  ArrowRight, CheckCircle2, ChevronDown, ChevronLeft,
  Heart, LogIn, LogOut, Menu, RefreshCw, Search, X
} from 'lucide-react';
import { api, clearSession, getStoredUser, saveSession } from './api.js';
import { ErrorState, Loading } from './components/Ui.jsx';

const SITUATION_ICONS = { cafe: '☕', transport: '🚌', shop: '🛒' };
const initialAuth = { mode: 'login', email: '', displayName: '', password: '', levelId: 1 };

function App() {
  const [user, setUser] = useState(getStoredUser());
  const [view, setView] = useState('home');
  const [mobileOpen, setMobileOpen] = useState(false);
  const [userMenuOpen, setUserMenuOpen] = useState(false);
  const [authOpen, setAuthOpen] = useState(false);
  const [auth, setAuth] = useState(initialAuth);
  const [authBusy, setAuthBusy] = useState(false);
  const [authError, setAuthError] = useState('');

  const [levels, setLevels] = useState([]);
  const [situations, setSituations] = useState([]);
  const [level, setLevel] = useState('A1');
  const [query, setQuery] = useState('');
  const [homeBusy, setHomeBusy] = useState(true);
  const [homeError, setHomeError] = useState('');
  const [serverOk, setServerOk] = useState(null);

  const [selected, setSelected] = useState(null);
  const [items, setItems] = useState([]);
  const [itemsBusy, setItemsBusy] = useState(false);
  const [itemsError, setItemsError] = useState('');
  const [dictionary, setDictionary] = useState([]);
  const [dictionaryBusy, setDictionaryBusy] = useState(false);
  const [dictionaryError, setDictionaryError] = useState('');
  const [progress, setProgress] = useState([]);
  const [progressBusy, setProgressBusy] = useState(false);
  const [progressError, setProgressError] = useState('');
  const [test, setTest] = useState(null);
  const [answers, setAnswers] = useState({});
  const [testBusy, setTestBusy] = useState(false);
  const [testError, setTestError] = useState('');
  const [result, setResult] = useState(null);
  const [toast, setToast] = useState('');

  const [homeReload, setHomeReload] = useState(0);

  useEffect(() => {
    let active = true;
    const mine = user ? api('/progress').catch(() => []) : Promise.resolve([]);
    Promise.all([api('/levels'), api(`/situations?level=${level}`), mine])
      .then(([lvls, sits, prog]) => { if (active) { setLevels(lvls); setSituations(sits); setProgress(prog); setServerOk(true); setHomeError(''); } })
      .catch(e => { if (active) { setHomeError(e.message); setServerOk(false); } })
      .finally(() => { if (active) setHomeBusy(false); });
    return () => { active = false; };
  }, [level, homeReload, user]);

  function loadHome() { setHomeBusy(true); setHomeReload(x => x + 1); }
  function changeLevel(code) { setHomeBusy(true); setLevel(code); }

  function notify(text) {
    setToast(text);
    window.setTimeout(() => setToast(''), 2300);
  }

  function requireAuth(target) {
    if (user) {
      setView(target); setMobileOpen(false);
      if (target === 'dictionary') loadDictionary();
      if (target === 'progress') loadProgress();
      return;
    }
    setAuthOpen(true); setAuthError('');
  }

  async function openSituation(situation) {
    setSelected(situation); setView('learning'); setItemsBusy(true); setItemsError('');
    try { setItems(await api(`/situations/${situation.id}/items`)); }
    catch (e) { setItemsError(e.message); }
    finally { setItemsBusy(false); }
  }

  async function loadDictionary() {
    setDictionaryBusy(true); setDictionaryError('');
    try { setDictionary(await api('/dictionary')); }
    catch (e) {
      if (e.status === 401) logout();
      setDictionaryError(e.message);
    } finally { setDictionaryBusy(false); }
  }

  async function addToDictionary(id) {
    if (!user) { setAuthOpen(true); return; }
    try { await api(`/dictionary/${id}`, { method: 'POST' }); notify('Додано до особистого словника'); }
    catch (e) { notify(e.status === 409 ? 'Ця фраза вже у словнику' : e.message); }
  }

  async function removeDictionary(id) {
    try { await api(`/dictionary/${id}`, { method: 'DELETE' }); setDictionary(x => x.filter(i => i.learningItemId !== id)); }
    catch (e) { setDictionaryError(e.message); }
  }

  async function loadProgress() {
    setProgressBusy(true); setProgressError('');
    try { setProgress(await api('/progress')); }
    catch (e) { setProgressError(e.message); }
    finally { setProgressBusy(false); }
  }

  async function startTest() {
    if (!selected) return;
    setView('test'); setTestBusy(true); setTestError(''); setResult(null); setAnswers({});
    try { setTest(await api(`/tests/by-situation/${selected.id}`)); }
    catch (e) { setTestError(e.message); }
    finally { setTestBusy(false); }
  }

  async function submitTest() {
    if (!user) { setAuthOpen(true); return; }
    if (!test) return;
    const payload = test.questions.map(q => ({ questionId: q.id, answer: answers[q.id] || '' }));
    if (payload.some(x => !x.answer)) { setTestError('Дайте відповідь на кожне питання.'); return; }
    setTestBusy(true); setTestError('');
    try { setResult(await api(`/tests/${test.id}/submit`, { method: 'POST', body: JSON.stringify({ answers: payload }) })); }
    catch (e) { setTestError(e.message); }
    finally { setTestBusy(false); }
  }

  async function submitAuth(e) {
    e.preventDefault(); setAuthBusy(true); setAuthError('');
    try {
      const path = auth.mode === 'login' ? '/auth/login' : '/auth/register';
      const body = auth.mode === 'login'
        ? { email: auth.email, password: auth.password }
        : { email: auth.email, displayName: auth.displayName, password: auth.password, levelId: Number(auth.levelId) };
      const response = await api(path, { method: 'POST', body: JSON.stringify(body) });
      saveSession(response); setUser({ email: response.email, displayName: response.displayName });
      setAuthOpen(false); setAuth(initialAuth); notify(`Вітаємо, ${response.displayName}!`);
    } catch (err) { setAuthError(err.message); }
    finally { setAuthBusy(false); }
  }

  function logout() { clearSession(); setUser(null); setView('home'); notify('Ви вийшли з облікового запису'); }

  const filtered = useMemo(() => situations.filter(s => `${s.title} ${s.description}`.toLowerCase().includes(query.toLowerCase())), [situations, query]);
  const nav = [
    ['home', 'Ситуації'], ['dictionary', 'Словник'], ['progress', 'Прогрес']
  ];

  return (
    <div className="app-shell">
      <header className="topbar">
        <button className="brand" onClick={() => setView('home')} title="На головну">
          <span className="brand-mark" aria-hidden="true"></span><strong>Мовний міст</strong>
        </button>
        <nav className={`nav ${mobileOpen ? 'nav-open' : ''}`}>
          {nav.map(([id,label]) => <button key={id} className={view===id?'active':''} onClick={() => id==='home'?(setView(id), setMobileOpen(false)):requireAuth(id)}>{label}</button>)}
        </nav>
        <div className="top-actions">
          {user ? <div className="user-menu">
              <button className="user-btn" aria-haspopup="menu" aria-expanded={userMenuOpen} onClick={() => setUserMenuOpen(x=>!x)}>
                <span className="avatar">{user.displayName.slice(0,1).toUpperCase()}</span><span className="user-name">{user.displayName}</span><ChevronDown size={16}/>
              </button>
              {userMenuOpen && <div className="user-dropdown" role="menu">
                <div className="user-dropdown-head"><strong>{user.displayName}</strong><small>{user.email}</small></div>
                <button role="menuitem" onClick={() => { setUserMenuOpen(false); requireAuth('progress'); }}>Мій прогрес</button>
                <button role="menuitem" className="danger" onClick={() => { setUserMenuOpen(false); logout(); }}><LogOut size={16}/> Вийти</button>
              </div>}
            </div>
                : <button className="btn btn-primary" onClick={() => setAuthOpen(true)}><LogIn size={17}/> Увійти</button>}
          <button className="menu-btn" aria-label={mobileOpen?'Закрити меню':'Відкрити меню'} onClick={() => setMobileOpen(x=>!x)}>{mobileOpen?<X/>:<Menu/>}</button>
        </div>
      </header>
      {serverOk===false && <div className="server-banner" role="alert">Сервер тимчасово недоступний. Спробуйте за хвилину. <button onClick={loadHome}><RefreshCw size={15}/> Оновити</button></div>}

      <main>
        {view === 'home' && Home()}
        {view === 'learning' && Learning()}
        {view === 'dictionary' && Dictionary()}
        {view === 'progress' && Progress()}
        {view === 'test' && Test()}
      </main>

      <footer><span>© 2026 «Мовний міст»</span><span>Навчальний застосунок · рівні A1–A2</span></footer>

      {authOpen && AuthModal()}
      {toast && <div className="toast"><CheckCircle2 size={18}/>{toast}</div>}
    </div>
  );

  function Home() {
    const done = progress.length;
    const average = done ? Math.round(progress.reduce((a,x)=>a+Number(x.bestScorePercent),0)/done) : 0;
    return <>
      <section className="hero">
        <div className="hero-copy"><span className="hero-pill">Рівні A1–A2</span><h1>Українська, яка знадобиться вже сьогодні</h1><p>Кав’ярня, транспорт, магазин: короткі фрази для живих ситуацій і тест за 2 хвилини.</p>
          <a className="btn btn-cta" href="#modules">Почати навчання <ArrowRight size={18}/></a>
        </div>
        {user && done > 0
          ? <div className="hero-card"><span className="hero-card-title">Ваш прогрес</span><div className="ring-row"><div className="ring" style={{'--p': `${average}%`}}><b>{average}%</b></div><div><strong>{done} з {situations.length || done} модулів</strong><small>середній найкращий результат</small></div></div></div>
          : <div className="hero-card"><span className="hero-card-title">Фраза дня · У кав’ярні</span><div className="phrase-ua">Рахунок, будь ласка.</div><div className="phrase-en">The bill, please.</div></div>}
      </section>
      <section className="content-section" id="modules">
        <div className="section-head"><h2>Оберіть ситуацію</h2>
          <div className="filters"><label className="search"><Search size={18}/><input value={query} onChange={e=>setQuery(e.target.value)} placeholder="Пошук ситуації…" aria-label="Пошук ситуації"/></label>
            <div className="level-switch" role="group" aria-label="Рівень">{(levels.length?levels:[{code:'A1'},{code:'A2'}]).map(l=><button key={l.code} className={level===l.code?'active':''} aria-pressed={level===l.code} onClick={()=>changeLevel(l.code)}>{l.code}</button>)}</div></div>
        </div>
        {homeBusy ? <div className="situation-grid">{[0,1,2].map(i=><div key={i} className="situation-card skeleton" aria-hidden="true"></div>)}</div> : homeError ? <ErrorState message={homeError} onRetry={loadHome}/> :
          <div className="situation-grid">{filtered.map(s=><button className="situation-card" key={s.id} onClick={()=>openSituation(s)}><span className="card-icon" aria-hidden="true">{SITUATION_ICONS[s.slug] ?? '🎓'}</span><h3>{s.title}</h3><p>{s.description}</p><span className="card-meta"><span>{s.level}</span><span className="card-go" aria-hidden="true"><ArrowRight size={18}/></span></span></button>)}
            {filtered.length===0&&(situations.length===0
              ? <div className="empty">Модулі рівня {level} готуються. <button className="btn btn-secondary" onClick={()=>changeLevel('A1')}>Перейти до A1</button></div>
              : <div className="empty">За запитом «{query}» нічого не знайдено.</div>)}</div>}
      </section>
    </>;
  }

  function Learning() {
    return <section className="content-section narrow"><button className="back" onClick={()=>setView('home')}><ChevronLeft size={18}/> До ситуацій</button>
      <div className="module-title"><div><span className="eyebrow">Ситуаційний модуль · {selected?.level}</span><h1>{selected?.title}</h1><p>{selected?.description}</p></div><button className="btn btn-primary" onClick={startTest}>Пройти тест</button></div>
      {itemsBusy?<Loading/>:itemsError?<ErrorState message={itemsError} onRetry={()=>openSituation(selected)}/>:<div className="learning-list">{items.map((item,n)=><article className="learning-card" key={item.id}><div className="learning-index">{String(n+1).padStart(2,'0')}</div><div className="learning-main"><h3>{item.ukrainianText}</h3><div className="translation">{item.englishTranslation}</div><p>{item.context}</p>{item.exampleResponse&&<div className="example"><span>Приклад відповіді</span>{item.exampleResponse}</div>}</div><button className="heart-btn" title="Додати до словника" onClick={()=>addToDictionary(item.id)}><Heart size={20}/></button></article>)}</div>}
    </section>;
  }

  function Dictionary() {
    return <section className="content-section narrow"><div className="section-head"><div><span className="eyebrow">Персональна добірка</span><h1>Мій словник</h1><p>Збережені слова та фрази для повторення.</p></div><span className="counter">{dictionary.length} фраз</span></div>
      {dictionaryBusy?<Loading/>:dictionaryError?<ErrorState message={dictionaryError} onRetry={loadDictionary}/>:dictionary.length===0?<div className="empty large">Ваш словник поки порожній. Додайте фрази з навчальних модулів.</div>:<div className="learning-list">{dictionary.map(i=><article className="learning-card" key={i.learningItemId}><div className="learning-main"><span className="level-tag">{i.situation}</span><h3>{i.ukrainianText}</h3><div className="translation">{i.englishTranslation}</div></div><button className="remove-btn" onClick={()=>removeDictionary(i.learningItemId)}>Видалити</button></article>)}</div>}
    </section>;
  }

  function Progress() {
    const average = progress.length ? Math.round(progress.reduce((a,x)=>a+Number(x.bestScorePercent),0)/progress.length) : 0;
    return <section className="content-section narrow"><span className="eyebrow">Результати навчання</span><h1>Мій прогрес</h1><div className="stats"><div><strong>{progress.length}</strong><span>модулів пройдено</span></div><div><strong>{average}%</strong><span>середній найкращий результат</span></div><div><strong>{progress.filter(x=>x.bestScorePercent>=80).length}</strong><span>модулів ≥ 80%</span></div></div>
      {progressBusy?<Loading/>:progressError?<ErrorState message={progressError} onRetry={loadProgress}/>:progress.length===0?<div className="empty large">Пройдіть перший тест, і тут з’явиться ваш прогрес.</div>:<div className="progress-list">{progress.map(p=><div className="progress-row" key={p.situationId}><div><strong>{p.situation}</strong><small>Найкращий результат</small></div><div className="progress-track"><span style={{width:`${Math.min(100,Number(p.bestScorePercent))}%`}}></span></div><b>{p.bestScorePercent}%</b></div>)}</div>}
    </section>;
  }

  function Test() {
    return <section className="content-section narrow"><button className="back" onClick={()=>setView('learning')}><ChevronLeft size={18}/> До матеріалу</button><span className="eyebrow">Самоперевірка</span><h1>{test?.title || `Тест: ${selected?.title||''}`}</h1>
      {testBusy&&!test?<Loading/>:testError&&!test?<ErrorState message={testError} onRetry={startTest}/>:result?<div className="result-card"><div className="score-ring"><strong>{result.scorePercent}%</strong><span>{result.correct} з {result.total}</span></div><div><h2>{result.scorePercent>=80?'Чудовий результат!':'Матеріал варто повторити'}</h2><p>Результат збережено у вашому профілі. Найкращий бал відображатиметься у розділі «Прогрес».</p><div className="result-actions"><button className="btn btn-primary" onClick={()=>requireAuth('progress')}>Переглянути прогрес</button><button className="btn btn-secondary" onClick={startTest}>Спробувати ще раз</button></div></div></div>:
      test&&<div className="questions">{test.questions.map((q,index)=><article className="question" key={q.id}><div className="question-number">{index+1}</div><h3>{q.prompt}</h3><div className="options">{q.options.map(opt=><label key={opt} className={answers[q.id]===opt?'selected':''}><input type="radio" name={`q-${q.id}`} value={opt} checked={answers[q.id]===opt} onChange={()=>setAnswers(a=>({...a,[q.id]:opt}))}/><span>{opt}</span></label>)}</div></article>)}{testError&&<div className="form-error">{testError}</div>}<button className="btn btn-primary submit-test" disabled={testBusy} onClick={submitTest}>{testBusy?'Перевіряємо…':'Завершити тест'}</button></div>}
    </section>;
  }

  function AuthModal() {
    return <div className="modal-backdrop" onMouseDown={e=>{if(e.target===e.currentTarget)setAuthOpen(false)}}><div className="modal"><button className="modal-close" onClick={()=>setAuthOpen(false)}><X/></button><span className="eyebrow">Особистий кабінет</span><h2>{auth.mode==='login'?'Вхід':'Створення облікового запису'}</h2><p>{auth.mode==='login'?'Продовжуйте навчання та зберігайте прогрес.':'Зареєструйтеся, щоб користуватися словником і тестами.'}</p>
      <form onSubmit={submitAuth}>{auth.mode==='register'&&<label>Ім’я<input required minLength="2" value={auth.displayName} onChange={e=>setAuth(a=>({...a,displayName:e.target.value}))} placeholder="Тарас"/></label>}<label>Електронна пошта<input required type="email" value={auth.email} onChange={e=>setAuth(a=>({...a,email:e.target.value}))} placeholder="student@example.com"/></label><label>Пароль<input required type="password" minLength="8" value={auth.password} onChange={e=>setAuth(a=>({...a,password:e.target.value}))} placeholder="Мінімум 8 символів"/></label>{auth.mode==='register'&&<label>Рівень<select value={auth.levelId} onChange={e=>setAuth(a=>({...a,levelId:e.target.value}))}><option value="1">A1</option><option value="2">A2</option></select></label>}{authError&&<div className="form-error">{authError}</div>}<button className="btn btn-primary full" disabled={authBusy}>{authBusy?'Надсилаємо…':auth.mode==='login'?'Увійти':'Зареєструватися'}</button></form>
      <button className="switch-auth" onClick={()=>{setAuthError('');setAuth({...initialAuth,mode:auth.mode==='login'?'register':'login'})}}>{auth.mode==='login'?'Немає облікового запису? Зареєструватися':'Вже маєте обліковий запис? Увійти'}</button></div></div>;
  }
}

export default App;
