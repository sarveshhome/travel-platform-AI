import { useState } from 'react';
import { hotelApi } from './api/hotelApi';

export default function HotelsPage() {
  const [city, setCity] = useState('London');
  const [checkIn, setCheckIn] = useState('2025-05-01');
  const [checkOut, setCheckOut] = useState('2025-05-05');
  const [guests, setGuests] = useState(1);
  const [rooms, setRooms] = useState(1);
  const [hotels, setHotels] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const search = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const data = await hotelApi.search({ city, checkIn, checkOut, guests, rooms });
      setHotels(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.message || 'Search failed');
      setHotels([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Hotels</h2>
      <form className="form-row" onSubmit={search}>
        <input value={city} onChange={(e) => setCity(e.target.value)} placeholder="City" />
        <input type="date" value={checkIn} onChange={(e) => setCheckIn(e.target.value)} />
        <input type="date" value={checkOut} onChange={(e) => setCheckOut(e.target.value)} />
        <input type="number" min="1" value={guests} onChange={(e) => setGuests(+e.target.value)} />
        <input type="number" min="1" value={rooms} onChange={(e) => setRooms(+e.target.value)} />
        <button type="submit" disabled={loading}>{loading ? 'Searching…' : 'Search'}</button>
      </form>

      {error && <div className="error">{error}</div>}
      {!loading && !error && hotels.length === 0 && (
        <p className="muted">No hotels yet. Run a search.</p>
      )}

      <div className="grid">
        {hotels.map((h) => (
          <div key={h.hotelId} className="card">
            <h3>{h.name} {'★'.repeat(h.starRating)}</h3>
            <p>{h.city}, {h.country}</p>
            <p><strong>{h.nightlyRate} {h.currency}</strong> / night</p>
            <p className="muted">
              {h.freeCancellation ? 'Free cancellation' : 'No free cancellation'} · {h.roomsAvailable} rooms
            </p>
          </div>
        ))}
      </div>
    </div>
  );
}