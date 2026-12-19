import { EstadoSistema } from '@/components/EstadoSistema'

export default function App() {
  return (
    <main className="min-h-screen bg-gray-50 px-4 py-10">
      <div className="mx-auto max-w-md rounded-xl bg-white p-6 shadow-sm">
        <h1 className="text-xl font-semibold text-gray-900">Sistema de Asistencia Agrícola</h1>
        <p className="mb-6 mt-1 text-sm text-gray-500">Fase 0 · Esqueleto del sistema</p>
        <EstadoSistema />
      </div>
    </main>
  )
}
