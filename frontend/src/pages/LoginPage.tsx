import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { useAuth } from '@/auth/contextoAuth'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'

/** RF02 / HU-02: inicio de sesión con correo y contraseña. */
export function LoginPage() {
  const { iniciarSesion } = useAuth()
  const navegar = useNavigate()
  const ubicacion = useLocation()
  const destino = (ubicacion.state as { desde?: string } | null)?.desde ?? '/'

  const [email, setEmail] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  const enviar = async (e: FormEvent) => {
    e.preventDefault()
    setEnviando(true)
    setError(null)
    try {
      await iniciarSesion(email.trim(), contrasena)
      navegar(destino, { replace: true })
    } catch (err) {
      setError(interpretarError(err))
      setContrasena('')
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Iniciar sesión</CardTitle>
        <CardDescription>Ingresá con tu correo y contraseña.</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={enviar} className="grid gap-4" noValidate>
          {error && (
            // 403 = cuenta sin activar: es una advertencia (el usuario puede resolverlo), no un error.
            <Aviso tipo={error.estado === 403 ? 'advertencia' : 'error'}>{error.mensaje}</Aviso>
          )}

          <CampoFormulario
            etiqueta="Correo electrónico"
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            error={error?.campos.email}
            required
          />
          <CampoFormulario
            etiqueta="Contraseña"
            type="password"
            autoComplete="current-password"
            value={contrasena}
            onChange={(e) => setContrasena(e.target.value)}
            error={error?.campos.contrasena}
            required
          />

          <Button type="submit" size="lg" disabled={enviando}>
            {enviando ? 'Ingresando…' : 'Ingresar'}
          </Button>

          <Link to="/olvide-contrasena" className="text-center text-sm text-muted-foreground underline-offset-4 hover:underline">
            ¿Olvidaste tu contraseña?
          </Link>
        </form>
      </CardContent>
    </Card>
  )
}
