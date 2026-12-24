import { Link, Route, Routes } from 'react-router-dom';
import SearchPage from './features/search/SearchPage.jsx';
import FlightsPage from './features/flights/FlightsPage.jsx';
import HotelsPage from './features/hotels/HotelsPage.jsx';
import CarsPage from './features/cars/CarsPage.jsx';
import ChatPage from './features/chat/ChatPage.jsx';

export default function App() {
  return (
    <div className="app">
      <header className="app-header">
        <h1>Travel Platform</h1>
        <nav className="app-nav">
          <Link to="/">Search</Link>
          <Link to="/flights">Flights</Link>
          <Link to="/hotels">Hotels</Link>
          <Link to="/cars">Cars</Link>
          <Link to="/chat">Chat</Link>
        </nav>
      </header>
      <main className="app-main">
        <Routes>
          <Route path="/" element={<SearchPage />} />
          <Route path="/flights" element={<FlightsPage />} />
          <Route path="/hotels" element={<HotelsPage />} />
          <Route path="/cars" element={<CarsPage />} />
          <Route path="/chat" element={<ChatPage />} />
        </Routes>
      </main>
    </div>
  );
}