import { useEffect, useState } from 'react'

function App() {
  const [programs, setPrograms] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  // Зарежда програмите от сървъра при отваряне на страницата
  useEffect(() => {
    async function loadPrograms() {
      try {
        const response = await fetch('/api/programs')

        if (!response.ok) {
          throw new Error('Server error')
        }

        const data = await response.json()
        setPrograms(data.filter((program) => program.isActive))
      } catch {
        setError('Програмите не могат да се заредят. Провери дали сървърът работи.')
      } finally {
        setLoading(false)
      }
    }

    loadPrograms()
  }, [])

  return (
    <>
      <header className="header">
        <h1>Детски лагери и школи</h1>
      </header>

      <main className="content">
        <h2>Програми</h2>

        {loading && <p>Зареждане...</p>}
        {error && <p className="error">{error}</p>}
        {!loading && !error && programs.length === 0 && (
          <p>Все още няма програми.</p>
        )}

        <div className="cards">
          {programs.map((program) => (
            <article className="card" key={program.id}>
              <span className="category">{program.category}</span>
              <h3>{program.name}</h3>
              <p>{program.description}</p>
              <p>
                Възраст: {program.minimumAge}–{program.maximumAge} години
              </p>
              <p className="price">{program.price.toFixed(2)} €</p>
            </article>
          ))}
        </div>
      </main>
    </>
  )
}

export default App