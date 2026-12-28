import { createBrowserRouter } from 'react-router'
import { RutaProtegida, SoloSinSesion } from '@/auth/RutaProtegida'
import { LayoutPrivado } from '@/components/layout/LayoutPrivado'
import { LayoutPublico } from '@/components/layout/LayoutPublico'
import { ActivarCuentaPage } from '@/pages/ActivarCuentaPage'
import { InicioPage } from '@/pages/InicioPage'
import { LoginPage } from '@/pages/LoginPage'
import { OlvideContrasenaPage } from '@/pages/OlvideContrasenaPage'
import { NoEncontradaPage, SinPermisoPage } from '@/pages/PaginasDeError'
import { PerfilPage } from '@/pages/PerfilPage'
import { RestablecerContrasenaPage } from '@/pages/RestablecerContrasenaPage'
import { ROLES, ROLES_ADMINISTRACION, ROLES_CREAN_LOTES } from '@/types/usuario'

/**
 * Mapa de pantallas. Las rutas /activar-cuenta y /restablecer-contrasena deben coincidir con los
 * enlaces que arma el backend en los correos (ResendEmailService / ConsolaEmailService).
 */
export const router = createBrowserRouter([
  {
    element: <LayoutPublico />,
    children: [
      // Solo sin sesión: con sesión iniciada redirigen al inicio
      {
        element: <SoloSinSesion />,
        children: [
          { path: '/login', element: <LoginPage /> },
          { path: '/olvide-contrasena', element: <OlvideContrasenaPage /> },
        ],
      },
      // Enlaces de los correos: accesibles siempre
      { path: '/activar-cuenta', element: <ActivarCuentaPage /> },
      { path: '/restablecer-contrasena', element: <RestablecerContrasenaPage /> },
    ],
  },
  {
    element: <RutaProtegida />,
    children: [
      {
        element: <LayoutPrivado />,
        children: [
          { path: '/', element: <InicioPage /> },
          { path: '/perfil', element: <PerfilPage /> },
          // Pantallas con mapa: se descargan recién al entrar (Leaflet pesa; importa con mala señal en el campo)
          { path: '/lotes', lazy: async () => ({ Component: (await import('@/pages/LotesPage')).LotesPage }) },
          { path: '/lotes/:id', lazy: async () => ({ Component: (await import('@/pages/LoteDetallePage')).LoteDetallePage }) },
          { path: '/lotes/:id/ciclo', lazy: async () => ({ Component: (await import('@/pages/CicloPage')).CicloPage }) },
          { path: '/simulador', lazy: async () => ({ Component: (await import('@/pages/SimuladorPage')).SimuladorPage }) },
          { path: '/lotes/:id/editar', lazy: async () => ({ Component: (await import('@/pages/EditorLotePage')).EditorLotePage }) },
          {
            element: <RutaProtegida roles={ROLES_CREAN_LOTES} />,
            children: [
              { path: '/lotes/nuevo', lazy: async () => ({ Component: (await import('@/pages/EditorLotePage')).EditorLotePage }) },
            ],
          },
          {
            element: <RutaProtegida roles={ROLES_ADMINISTRACION} />,
            children: [
              // Pantallas de administración: las usan pocos usuarios, se descargan recién al entrar
              { path: '/usuarios', lazy: async () => ({ Component: (await import('@/pages/UsuariosPage')).UsuariosPage }) },
              { path: '/usuarios/nuevo', lazy: async () => ({ Component: (await import('@/pages/RegistrarUsuarioPage')).RegistrarUsuarioPage }) },
            ],
          },
          {
            element: <RutaProtegida roles={[ROLES.SuperAdministrador]} />,
            children: [
              { path: '/auditoria', lazy: async () => ({ Component: (await import('@/pages/AuditoriaPage')).AuditoriaPage }) },
              { path: '/productos', lazy: async () => ({ Component: (await import('@/pages/ProductosPage')).ProductosPage }) },
            ],
          },
          { path: '/sin-permiso', element: <SinPermisoPage /> },
          { path: '*', element: <NoEncontradaPage /> },
        ],
      },
    ],
  },
])
