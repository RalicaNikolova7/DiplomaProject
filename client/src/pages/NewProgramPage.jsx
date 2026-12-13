import { useState } from 'react'

function NewProgramPage({ onCreated }) {
  const [error, setError] = useState('')
  const [sending, setSending] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')

    const form = Object.fromEntries(new FormData(event.currentTarget))

    // Полетата от формата са текст, а сървърът очаква числа
    const program = {
      name: form.name,
      description: form.description,
      category: form.category,
      minimumAge: Number(form.minimumAge),
      maximumAge: Number(form.maximumAge),
      price: Number(form.price),
      isActive: true,
    }

    if (program.maximumAge < program.minimumAge) {
      setError('Възрастта „до“ трябва да е равна или по-голяма от възрастта „от“.')
      return
    }

    setSending(true)

    try {
      const response = await fetch('/api/programs', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(program),
      })

      if (response.ok) {
        onCreated()
      } else if (response.status === 401 || response.status === 403) {
        setError('Само организатор може да добавя програми. Влез отново.')
      } else {
        setError('Програмата не е записана. Провери данните.')
      }
    } catch {
      setError('Няма връзка със сървъра. Опитай отново.')
    } finally {
      setSending(false)
    }
  }

  return (
    <section className="card form-card">
      <h2>Нова програма</h2>

      <form onSubmit={handleSubmit}>
        <label>
          Име
          <input name="name" maxLength="150" required />
        </label>

        <label>
          Описание
          <textarea name="description" rows="3" maxLength="1000" />
        </label>

        <label>
          Категория
          <input name="category" maxLength="100" required />
        </label>

        <label>
          Възраст от
          <input name="minimumAge" type="number" min="0" max="18" required />
        </label>

        <label>
          Възраст до
          <input name="maximumAge" type="number" min="0" max="18" required />
        </label>

        <label>
          Цена в евро
          <input
            name="price"
            type="number"
            min="0"
            max="999999"
            step="0.01"
            required
          />
        </label>

        {error && <p className="error" role="alert">{error}</p>}

        <button type="submit" disabled={sending}>
          Запази програмата
        </button>
      </form>
    </section>
  )
}

export default NewProgramPage