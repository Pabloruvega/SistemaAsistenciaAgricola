import { RouterProvider } from 'react-router/dom'
import { AuthProvider } from '@/auth/AuthProvider'
import { Toaster } from '@/components/ui/sonner'
import { router } from '@/router'

export default function App() {
  return (
    <AuthProvider>
      <RouterProvider router={router} />
      {/* RNF15: avisos de éxito / advertencia / error con colores e íconos distintos.
          theme="light" fijo hasta definir si el sistema tendrá modo oscuro. */}
      <Toaster theme="light" position="top-center" richColors closeButton />
    </AuthProvider>
  )
}
