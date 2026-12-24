import { useState } from 'react';
import axios from 'axios';

const chatClient = axios.create({ baseURL: '/api/orchestrator', timeout: 90000 });

export default function ChatPage() {
  const [sessionId] = useState(() => `sess-${Date.now()}`);
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const send = async (e) => {
    e.preventDefault();
    if (!input.trim() || loading) return;
    const userMsg = input.trim();
    setInput('');
    setMessages((m) => [...m, { role: 'user', text: userMsg }]);
    setLoading(true);
    setError(null);

    try {
      const res = await chatClient.post('/chat', {
        sessionId,
        message: userMsg,
        idempotencyKey: `${sessionId}-${Date.now()}`
      });
      const data = res.data;
      const text = data.message || data.escalation?.details || JSON.stringify(data);
      setMessages((m) => [...m, { role: 'agent', text }]);
    } catch (err) {
      const msg = err?.response?.data?.error || err.message || 'Chat failed';
      setError(msg);
      setMessages((m) => [...m, { role: 'agent', text: `Error: ${msg}` }]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2>Chat with Orchestrator</h2>
      <p className="muted">Session: {sessionId}</p>
      <div className="chat-box">
        {messages.length === 0 && (
          <p className="muted">Say something like "Find flights JFK to LHR on 2025-05-01".</p>
        )}
        {messages.map((m, i) => (
          <div key={i} className={`chat-msg ${m.role}`}>{m.text}</div>
        ))}
        {loading && <div className="chat-msg agent">Thinking…</div>}
      </div>
      {error && <div className="error">{error}</div>}
      <form className="form-row" onSubmit={send}>
        <input
          style={{ flex: 1, minWidth: 300 }}
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="Ask the orchestrator…"
          disabled={loading}
        />
        <button type="submit" disabled={loading || !input.trim()}>
          {loading ? 'Sending…' : 'Send'}
        </button>
      </form>
    </div>
  );
}