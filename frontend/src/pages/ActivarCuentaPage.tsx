import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { Aviso } from '@/components/Aviso'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError } from '@/lib/api'
import { activarCuenta } from '@/services/authService'

type Estado = { tipo: 'inicial' } | { tipo: 'enviando' } | { tipo: 'activada' } | { tipo: 'error'; mensaje: string }

/**
 * RF01: destino del enlace que llega por correo (/activar-cuenta?token=...).
 *
 * La activación se hace con un botón y no automáticamente al abrir la página, porque algunos
 * programas de correo abren los enlaces por su cuenta para revisarlos y podrían gastar el token
 * (es de un solo uso) antes que la persona.
 */
export function ActivarCuentaPage() {
  const [parametros] = useSearchParams()
  const token = parametros.get('token')
  const [estado, setEstado] = useState<Estado>({ tipo: 'inicial' })

  const activar = async () => {
    if (!token) return
    setEstado({ tipo: 'enviando' })
    try {
      await activarCuenta(token)
      setEstado({ tipo: 'activada' })
    } catch (err) {
      setEstado({ tipo: 'error', mensaje: interpretarError(err).mensaje })
    }
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Activar cuenta</CardTitle>
        <CardDescription>Último paso para empezar a usar el sistema.</CardDescription>
      </CardHeader>
      <CardContent className="grid gap-4">
        {!token && (
          <Aviso tipo="error">
            El enlace no es válido: le falta el código de activación. Abrí el enlace completo que recibiste por correo.
          </Aviso>
        )}

        {token && estado.tipo !== 'activada' && (
          <>
            {estado.tipo === 'error' && (
              <Aviso tipo="error">
                {estado.mensaje} Si el enlace expiró, pedile al administrador que te envíe uno nuevo.
              </Aviso>
            )}
            <Button size="lg" onClick={activar} disabled={estado.tipo === 'enviando'}>
              {estado.tipo === 'enviando' ? 'Activando…' : 'Activar mi cuenta'}
            </Button>
          </>
        )}

        {estado.tipo === 'activada' && (
          <>
            <Aviso tipo="exito">¡Listo! Tu cuenta quedó activada. Ya podés iniciar sesión.</Aviso>
            <Link to="/login" className={buttonVariants({ size: 'lg' })}>
              Ir a iniciar sesión
            </Link>
          </>
        )}
      </CardContent>
    </Card>
  )
}
