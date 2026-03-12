import type { Bowler } from './App'
import './App.css'

// ---------------------------------------------------------------------------
// Table component that displays the list of bowlers.
// ---------------------------------------------------------------------------
// Responsibilities:
// - Receive an array of Bowler objects from its parent (App)
// - Render a semantic HTML <table> with a header row
// - Show all required columns:
//   * Bowler Name (First, Middle, Last)
//   * Team Name
//   * Address
//   * City
//   * State
//   * Zip
//   * Phone Number
// ---------------------------------------------------------------------------
interface BowlerTableProps {
  bowlers: Bowler[]
}

export function BowlerTable({ bowlers }: BowlerTableProps) {
  return (
    <section className="table-section">
      <table className="bowler-table">
        <thead>
          <tr>
            <th>Bowler Name</th>
            <th>Team Name</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {bowlers.map((bowler, index) => {
            // For the bowler name, we combine first, middle (if present), and last.
            const fullName = [
              bowler.firstName,
              bowler.middleInitial ?? '',
              bowler.lastName,
            ]
              .filter((part) => part && part.trim().length > 0)
              .join(' ')

            return (
              <tr key={index}>
                <td>{fullName}</td>
                <td>{bowler.teamName}</td>
                <td>{bowler.address}</td>
                <td>{bowler.city}</td>
                <td>{bowler.state}</td>
                <td>{bowler.zip}</td>
                <td>{bowler.phoneNumber}</td>
              </tr>
            )
          })}
        </tbody>
      </table>
    </section>
  )
}

