import { useState } from 'react'

// Превежда отговора на сървъра в разбираемо съобщение
async function getErrorMessage(response) {
  if (response.status === 401) {
    return 'Грешен имейл или парола.'
  }

  if (response.status === 400) {
    const data = await response.json()

    if (data.errors?.DuplicateEmail) {
      return 'Вече има акаунт с този имейл.'
    }

    return 'Провери данните. Паролата трябва да отговаря на изискванията.'
  }

  return 'Няма връзка със сървъра. Опитай отново.'
}

function AuthPage({ onLogin }) {
  const [isRegister, setIsRegister] = useState(false)
  const [error, setError] = useState('')
  const [sending, setSending] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setSending(true)

    const formData = new FormData(event.currentTarget)
    const url = isRegister ? '/api/auth/register' : '/api/auth/login'

    try {
      const response = await fetch(url, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(Object.fromEntries(formData)),
      })

      if (response.ok) {
        onLogin(await response.json())
      } else {
        setError(await getErrorMessage(response))
      }
    } catch {
      setError('Няма връзка със сървъра. Опитай отново.')
    } finally {
      setSending(false)
    }
  }

  function switchMode() {
    setIsRegister(!isRegister)
    setError('')
  }

  return (
    <section className="card form-card">
      <h2>{isRegister ? 'Регистрация на родител' : 'Вход'}</h2>

      <form onSubmit={handleSubmit}>
        {isRegister && (
          <>
            <label>
              Име
              <input name="firstName" maxLength="100" required />
            </label>
            <label>
              Фамилия
              <input name="lastName" maxLength="100" required />
            </label>
          </>
        )}

        <label>
          Имейл
          <input name="email" type="email" autoComplete="email" required />
        </label>

        <label>
          Парола
          <input
            name="password"
            type="password"
            autoComplete={isRegister ? 'new-password' : 'current-password'}
            required
          />
        </label>

        {isRegister && (
          <p className="hint">
            Поне 8 символа: главна и малка буква, цифра и символ.
          </p>
        )}

        {error && <p className="error" role="alert">{error}</p>}

        <button type="submit" disabled={sending}>
          {isRegister ? 'Създай акаунт' : 'Вход'}
        </button>
      </form>

      <button type="button" className="link" onClick={switchMode}>
        {isRegister ? 'Вече имам акаунт' : 'Нямам акаунт, искам регистрация'}
      </button>
    </section>
  )
}

export default AuthPage