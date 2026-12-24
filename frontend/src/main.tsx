import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
// Estilos de Leaflet (mapas). Van antes de index.css para que Tailwind pueda sobrescribirlos.
import 'leaflet/dist/leaflet.css'
import './index.css'
import App from './App.tsx'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
