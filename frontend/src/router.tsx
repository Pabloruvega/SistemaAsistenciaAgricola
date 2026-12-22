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
import { RegistrarUsuarioPage } from '@/pages/RegistrarUsuarioPage'
import { UsuariosPage } from '@/pages/UsuariosPage'
import { AuditoriaPage } from '@/pages/AuditoriaPage'
import { RestablecerContrasenaPage } from '@/pages/RestablecerContrasenaPage'
import { ROLES, ROLES_ADMINISTRACION } from '@/types/usuario'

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
          {
            element: <RutaProtegida roles={ROLES_ADMINISTRACION} />,
            children: [
              { path: '/usuarios', element: <UsuariosPage /> },
              { path: '/usuarios/nuevo', element: <RegistrarUsuarioPage /> },
            ],
          },
          {
            element: <RutaProtegida roles={[ROLES.SuperAdministrador]} />,
            children: [{ path: '/auditoria', element: <AuditoriaPage /> }],
          },
          { path: '/sin-permiso', element: <SinPermisoPage /> },
          { path: '*', element: <NoEncontradaPage /> },
        ],
      },
    ],
  },
])
