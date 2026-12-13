import { useEffect, useState } from 'react'
import AuthPage from './pages/AuthPage.jsx'
import ChildrenPage from './pages/ChildrenPage.jsx'
import EnrollmentsPage from './pages/EnrollmentsPage.jsx'
import NewProgramPage from './pages/NewProgramPage.jsx'
import ProgramsPage from './pages/ProgramsPage.jsx'

function App() {
  const [user, setUser] = useState(null)
  const [page, setPage] = useState('programs')

  const isOrganizer = user?.roles.includes('Organizer')
  const isParent = user?.roles.includes('Parent')

  // При отваряне на сайта пита сървъра кой е текущият потребител
  useEffect(() => {
    async function loadUser() {
      const response = await fetch('/api/auth/me')

      if (response.ok) {
        setUser(await response.json())
      }
    }

    loadUser()
  }, [])

  function handleLogin(newUser) {
    setUser(newUser)
    setPage('programs')
  }

  async function handleLogout() {
    const response = await fetch('/api/auth/logout', { method: 'POST' })

    // 401 значи, че входът вече е изтекъл
    if (response.ok || response.status === 401) {
      setUser(null)
      setPage('programs')
    }
  }

  return (
    <>
      <header className="header">
        <h1>Детски лагери и школи</h1>

        <nav>
          <button type="button" onClick={() => setPage('programs')}>
            Програми
          </button>

          {isOrganizer && (
            <button type="button" onClick={() => setPage('new-program')}>
              Нова програма
            </button>
          )}

          {isParent && (
            <button type="button" onClick={() => setPage('children')}>
              Моите деца
            </button>
          )}

          {user && (
            <button type="button" onClick={() => setPage('enrollments')}>
              {isOrganizer ? 'Заявки' : 'Записване'}
            </button>
          )}

          {user ? (
            <>
              <span>
                {user.firstName} {user.lastName}
              </span>
              <button type="button" onClick={handleLogout}>
                Изход
              </button>
            </>
          ) : (
            <button type="button" onClick={() => setPage('auth')}>
              Вход
            </button>
          )}
        </nav>
      </header>

      <main className="content">
        {page === 'programs' && <ProgramsPage isOrganizer={isOrganizer} />}
        {page === 'auth' && <AuthPage onLogin={handleLogin} />}
        {page === 'new-program' && isOrganizer && (
          <NewProgramPage onCreated={() => setPage('programs')} />
        )}
        {page === 'children' && isParent && <ChildrenPage />}
        {page === 'enrollments' && user && (
          <EnrollmentsPage isOrganizer={isOrganizer} />
        )}
      </main>
    </>
  )
}

export default App