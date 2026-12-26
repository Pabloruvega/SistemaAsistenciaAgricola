import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { ArrowLeft } from 'lucide-react'
import { EncabezadoAcceso } from '@/components/EncabezadoAcceso'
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
    <>
      <Link
        to="/login"
        className="mb-5 inline-flex min-h-8 items-center gap-1.5 text-sm font-semibold text-primary underline-offset-4 hover:underline"
      >
        <ArrowLeft className="size-4" aria-hidden="true" />
        Volver a iniciar sesión
      </Link>
      <EncabezadoAcceso
        etiqueta="Recuperar contraseña"
        titulo="Volvamos a entrar."
        descripcion="Te enviamos un enlace para elegir una contraseña nueva. Vence a los 30 minutos."
      />
      {mensajeEnviado ? (
        <div className="grid gap-4">
          <Aviso tipo="exito">{mensajeEnviado}</Aviso>
          <p className="text-sm text-muted-foreground">Si no lo ves, revisá la carpeta de correo no deseado.</p>
        </div>
      ) : (
        <form onSubmit={enviar} className="grid gap-5" noValidate>
          {error && <Aviso tipo="error">{error.mensaje}</Aviso>}
          <CampoFormulario
            etiqueta="Correo electrónico"
            type="email"
            autoComplete="email"
            placeholder="nombre@campo.com"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            error={error?.campos.email}
            required
          />
          <Button type="submit" size="lg" disabled={enviando}>
            {enviando ? 'Enviando…' : 'Enviar enlace'}
          </Button>
        </form>
      )}
    </>
  )
}
