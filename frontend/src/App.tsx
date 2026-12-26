import { RouterProvider } from 'react-router/dom'
import { ThemeProvider } from 'next-themes'
import { AuthProvider } from '@/auth/AuthProvider'
import { Toaster } from '@/components/ui/sonner'
import { router } from '@/router'

export default function App() {
  return (
    // Modo claro / oscuro: pone la clase "dark" en <html>. Sin elección guardada, sigue al sistema operativo.
    <ThemeProvider attribute="class" defaultTheme="system" enableSystem storageKey="saa.tema" disableTransitionOnChange>
      <AuthProvider>
        <RouterProvider router={router} />
        {/* RNF15: avisos de éxito / advertencia / error con colores e íconos distintos. Siguen el tema elegido. */}
        <Toaster position="top-center" richColors closeButton />
      </AuthProvider>
    </ThemeProvider>
  )
}
