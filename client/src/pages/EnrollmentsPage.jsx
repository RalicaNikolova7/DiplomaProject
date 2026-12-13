import { useEffect, useState } from 'react'
import EnrollForm from './EnrollForm.jsx'

// Превод на статусите, които връща сървърът
const statusNames = {
  Pending: 'Чака одобрение',
  Confirmed: 'Одобрена',
  Rejected: 'Отказана',
  Waitlisted: 'В списък на чакащите',
  Cancelled: 'Отменена',
}

function formatDate(date) {
  return new Date(date).toLocaleDateString('bg-BG')
}

function EnrollmentsPage({ isOrganizer }) {
  const [enrollments, setEnrollments] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [reloadCount, setReloadCount] = useState(0)

  // Организаторът вижда всички заявки, а родителят само своите.
  // Списъкът се зарежда отново след всяка промяна
  useEffect(() => {
    async function loadEnrollments() {
      const url = isOrganizer ? '/api/enrollments' : '/api/enrollments/mine'

      try {
        const response = await fetch(url)

        if (!response.ok) {
          throw new Error('Server error')
        }

        setEnrollments(await response.json())
      } catch {
        setError('Заявките не могат да се заредят. Опитай отново.')
      } finally {
        setLoading(false)
      }
    }

    loadEnrollments()
  }, [isOrganizer, reloadCount])

  function reload() {
    setReloadCount(reloadCount + 1)
  }

  // action е "confirm" (одобри) или "reject" (откажи)
  async function handleAnswer(id, action) {
    setError('')

    try {
      const response = await fetch(`/api/enrollments/${id}/${action}`, {
        method: 'PUT',
      })

      if (!response.ok) {
        throw new Error('Server error')
      }

      reload()
    } catch {
      setError('Заявката не е променена. Опитай отново.')
    }
  }

  return (
    <>
      {!isOrganizer && (
        <>
          <h2>Запиши дете</h2>
          <EnrollForm onCreated={reload} />
        </>
      )}

      <h2>{isOrganizer ? 'Заявки за записване' : 'Моите заявки'}</h2>

      {loading && <p>Зареждане...</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && enrollments.length === 0 && (
        <p>Все още няма заявки.</p>
      )}

      <div className="cards">
        {enrollments.map((enrollment) => (
          <article className="card" key={enrollment.id}>
            <span className="category">{statusNames[enrollment.status]}</span>
            <h3>{enrollment.childName}</h3>
            <p>
              {enrollment.programName}, {enrollment.shiftName}
            </p>
            <p>
              {formatDate(enrollment.startDate)} – {formatDate(enrollment.endDate)}
            </p>

            {isOrganizer && enrollment.status === 'Pending' && (
              <div className="actions">
                <button
                  type="button"
                  onClick={() => handleAnswer(enrollment.id, 'confirm')}
                >
                  Одобри
                </button>
                <button
                  type="button"
                  className="secondary"
                  onClick={() => handleAnswer(enrollment.id, 'reject')}
                >
                  Откажи
                </button>
              </div>
            )}
          </article>
        ))}
      </div>
    </>
  )
}

export default EnrollmentsPage
