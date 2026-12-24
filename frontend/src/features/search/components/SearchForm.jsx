import { useState } from 'react';

export function SearchForm({ onSearch }) {
  const [origin, setOrigin] = useState('JFK');
  const [destination, setDestination] = useState('LHR');
  const [departureDate, setDepartureDate] = useState('2025-05-01');
  const [passengers, setPassengers] = useState(1);
  const [cabinClass, setCabinClass] = useState('Economy');

  const submit = (e) => {
    e.preventDefault();
    onSearch({ origin, destination, departureDate, passengers, cabinClass });
  };

  return (
    <form onSubmit={submit} className="search-form">
      <input value={origin} onChange={(e) => setOrigin(e.target.value)} placeholder="Origin" />
      <input value={destination} onChange={(e) => setDestination(e.target.value)} placeholder="Destination" />
      <input type="date" value={departureDate} onChange={(e) => setDepartureDate(e.target.value)} />
      <input type="number" min="1" value={passengers} onChange={(e) => setPassengers(+e.target.value)} />
      <select value={cabinClass} onChange={(e) => setCabinClass(e.target.value)}>
        <option>Economy</option><option>Premium</option><option>Business</option><option>First</option>
      </select>
      <button type="submit">Search</button>
    </form>
  );
}