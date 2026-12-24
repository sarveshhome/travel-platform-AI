import { useState } from 'react';
import { flightApi } from './api/flightApi';

export default function FlightsPage() {
  const [origin, setOrigin] = useState('JFK');
  const [destination, setDestination] = useState('LHR');
  const [departureDate, setDepartureDate] = useState('2025-05-01');
  const [passengers, setPassengers] = useState(1);
  const [cabinClass, setCabinClass] = useState('Economy');
  const [flights, setFlights] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const search = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const data = await flightApi.search({
        origin, destination, departureDate, passengers, cabinClass
      });
      setFlights(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.message || 'Search failed');
      setFlights([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Flights</h2>
      <form className="form-row" onSubmit={search}>
        <input value={origin} onChange={(e) => setOrigin(e.target.value)} placeholder="Origin" />
        <input value={destination} onChange={(e) => setDestination(e.target.value)} placeholder="Destination" />
        <input type="date" value={departureDate} onChange={(e) => setDepartureDate(e.target.value)} />
        <input type="number" min="1" value={passengers} onChange={(e) => setPassengers(+e.target.value)} />
        <select value={cabinClass} onChange={(e) => setCabinClass(e.target.value)}>
          <option>Economy</option><option>Premium</option><option>Business</option><option>First</option>
        </select>
        <button type="submit" disabled={loading}>{loading ? 'Searching…' : 'Search'}</button>
      </form>

      {error && <div className="error">{error}</div>}
      {!loading && !error && flights.length === 0 && (
        <p className="muted">No flights yet. Run a search.</p>
      )}

      <div className="grid">
        {flights.map((f) => (
          <div key={f.flightId} className="card">
            <h3>{f.airline} {f.flightNumber}</h3>
            <p>{f.origin} → {f.destination}</p>
            <p className="muted">
              {new Date(f.departureUtc).toLocaleString()} → {new Date(f.arrivalUtc).toLocaleString()}
            </p>
            <p><strong>{f.price} {f.currency}</strong> · {f.cabinClass}</p>
            <p className="muted">Seats: {f.seatsAvailable}</p>
          </div>
        ))}
      </div>
    </div>
  );
}