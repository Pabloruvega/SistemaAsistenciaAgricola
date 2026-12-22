import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { solicitarRecuperacion } from '@/services/authService'

/**
 * RF03 / HU-03: pedir el enlace para restablecer la contraseña.
 * El backend responde lo mismo exista o no el correo, para no revelar qué correos están registrados.
 */
export function OlvideContrasenaPage() {
  const [email, setEmail] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)
  const [mensajeEnviado, setMensajeEnviado] = useState<string | null>(null)

  const enviar = async (e: FormEvent) => {
    e.preventDefault()
    setEnviando(true)
    setError(null)
    try {
      const { mensaje } = await solicitarRecuperacion(email.trim())
      setMensajeEnviado(mensaje)
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Recuperar contraseña</CardTitle>
        <CardDescription>Te enviamos un enlace para elegir una contraseña nueva. Vence a los 30 minutos.</CardDescription>
      </CardHeader>
      <CardContent>
        {mensajeEnviado ? (
          <div className="grid gap-4">
            <Aviso tipo="exito">{mensajeEnviado}</Aviso>
            <p className="text-sm text-muted-foreground">Si no lo ves, revisá la carpeta de correo no deseado.</p>
            <Link to="/login" className="text-center text-sm underline-offset-4 hover:underline">
              Volver a iniciar sesión
            </Link>
          </div>
        ) : (
          <form onSubmit={enviar} className="grid gap-4" noValidate>
            {error && <Aviso tipo="error">{error.mensaje}</Aviso>}
            <CampoFormulario
              etiqueta="Correo electrónico"
              type="email"
              autoComplete="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              error={error?.campos.email}
              required
            />
            <Button type="submit" size="lg" disabled={enviando}>
              {enviando ? 'Enviando…' : 'Enviar enlace'}
            </Button>
            <Link to="/login" className="text-center text-sm text-muted-foreground underline-offset-4 hover:underline">
              Volver a iniciar sesión
            </Link>
          </form>
        )}
      </CardContent>
    </Card>
  )
}
