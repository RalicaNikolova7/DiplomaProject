import { useEffect, useState } from 'react'

function ChildrenPage() {
  const [children, setChildren] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [sending, setSending] = useState(false)

  // Зарежда децата на текущия родител при отваряне на страницата
  useEffect(() => {
    async function loadChildren() {
      try {
        const response = await fetch('/api/children')

        if (!response.ok) {
          throw new Error('Server error')
        }

        setChildren(await response.json())
      } catch {
        setError('Децата не могат да се заредят. Опитай отново.')
      } finally {
        setLoading(false)
      }
    }

    loadChildren()
  }, [])

  // Изпраща новото дете към сървъра и го добавя в списъка
  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setSending(true)

    const form = event.currentTarget

    try {
      const response = await fetch('/api/children', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(Object.fromEntries(new FormData(form))),
      })

      if (response.ok) {
        const child = await response.json()
        setChildren([...children, child])
        form.reset()
      } else if (response.status === 400) {
        setError('Провери данните. Детето трябва да е между 0 и 18 години.')
      } else {
        setError('Детето не е записано. Влез отново и опитай пак.')
      }
    } catch {
      setError('Няма връзка със сървъра. Опитай отново.')
    } finally {
      setSending(false)
    }
  }

  return (
    <>
      <h2>Моите деца</h2>

      {loading && <p>Зареждане...</p>}
      {!loading && children.length === 0 && <p>Все още няма добавени деца.</p>}

      <div className="cards">
        {children.map((child) => (
          <article className="card" key={child.id}>
            <h3>
              {child.firstName} {child.lastName}
            </h3>
            <p>
              Дата на раждане:{' '}
              {new Date(child.dateOfBirth).toLocaleDateString('bg-BG')}
            </p>
          </article>
        ))}
      </div>

      <h2>Добави дете</h2>

      <form className="card" onSubmit={handleSubmit}>
        <label>
          Име
          <input name="firstName" maxLength="100" required />
        </label>

        <label>
          Фамилия
          <input name="lastName" maxLength="100" required />
        </label>

        <label>
          Дата на раждане
          <input name="dateOfBirth" type="date" required />
        </label>

        {error && <p className="error" role="alert">{error}</p>}

        <button type="submit" disabled={sending}>
          Добави
        </button>
      </form>
    </>
  )
}

export default ChildrenPage