import { useEffect, useState } from 'react'

function formatDate(date) {
  return new Date(date).toLocaleDateString('bg-BG')
}

function EnrollForm({ onCreated }) {
  const [children, setChildren] = useState([])
  const [shifts, setShifts] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [sending, setSending] = useState(false)

  // Зарежда децата на родителя и смените, които още не са започнали
  useEffect(() => {
    async function loadOptions() {
      try {
        const childrenResponse = await fetch('/api/children')
        const shiftsResponse = await fetch('/api/shifts')

        if (!childrenResponse.ok || !shiftsResponse.ok) {
          throw new Error('Server error')
        }

        const allShifts = await shiftsResponse.json()

        setChildren(await childrenResponse.json())
        setShifts(
          allShifts.filter((shift) => new Date(shift.startDate) > new Date()),
        )
      } catch {
        setError('Данните не могат да се заредят. Опитай отново.')
      } finally {
        setLoading(false)
      }
    }

    loadOptions()
  }, [])

  // Изпраща заявка за записване
  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setSending(true)

    const form = new FormData(event.currentTarget)

    try {
      const response = await fetch('/api/enrollments', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          childId: Number(form.get('childId')),
          shiftId: Number(form.get('shiftId')),
        }),
      })

      if (response.ok) {
        onCreated()
      } else if (response.status === 400) {
        // Сървърът обяснява защо заявката не е приета
        setError(await response.text())
      } else {
        setError('Заявката не е изпратена. Влез отново и опитай пак.')
      }
    } catch {
      setError('Няма връзка със сървъра. Опитай отново.')
    } finally {
      setSending(false)
    }
  }

  if (loading) {
    return <p>Зареждане...</p>
  }

  if (!error && children.length === 0) {
    return <p>Първо добави дете от страницата „Моите деца“.</p>
  }

  if (!error && shifts.length === 0) {
    return <p>В момента няма предстоящи смени.</p>
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <label>
        Дете
        <select name="childId" required>
          {children.map((child) => (
            <option key={child.id} value={child.id}>
              {child.firstName} {child.lastName}
            </option>
          ))}
        </select>
      </label>

      <label>
        Програма и смяна
        <select name="shiftId" required>
          {shifts.map((shift) => (
            <option key={shift.id} value={shift.id}>
              {shift.programName}, {shift.name} ({formatDate(shift.startDate)} –{' '}
              {formatDate(shift.endDate)})
            </option>
          ))}
        </select>
      </label>

      {error && <p className="error" role="alert">{error}</p>}

      <button type="submit" disabled={sending}>
        Изпрати заявка
      </button>
    </form>
  )
}

export default EnrollForm
