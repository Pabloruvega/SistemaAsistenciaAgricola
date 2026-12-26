import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { useAuth } from '@/auth/contextoAuth'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { ArrowRight, ShieldCheck } from 'lucide-react'
import { EncabezadoAcceso } from '@/components/EncabezadoAcceso'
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
    <>
      <EncabezadoAcceso etiqueta="Iniciar sesión" titulo="Qué bueno verte." descripcion="Ingresá con el correo que te dio el administrador." />
      <form onSubmit={enviar} className="grid gap-5" noValidate>
        {error && (
          // 403 = cuenta sin activar: es una advertencia (el usuario puede resolverlo), no un error.
          <Aviso tipo={error.estado === 403 ? 'advertencia' : 'error'}>{error.mensaje}</Aviso>
        )}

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
        <div className="grid gap-2">
          <CampoFormulario
            etiqueta="Contraseña"
            type="password"
            autoComplete="current-password"
            value={contrasena}
            onChange={(e) => setContrasena(e.target.value)}
            error={error?.campos.contrasena}
            mostrarOcultar
            required
          />
          <Link to="/olvide-contrasena" className="justify-self-end py-1 text-sm font-semibold text-primary underline-offset-4 hover:underline">
            ¿Olvidaste tu contraseña?
          </Link>
        </div>

        <Button type="submit" size="lg" disabled={enviando}>
          {enviando ? 'Ingresando…' : 'Ingresar'}
          {!enviando && <ArrowRight aria-hidden="true" />}
        </Button>

        <p className="flex items-start gap-2.5 rounded-lg bg-muted px-3.5 py-3 text-[13px] leading-relaxed text-foreground/80">
          <ShieldCheck className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
          Después de 5 intentos fallidos, la cuenta se bloquea 15 minutos.
        </p>
        <p className="text-center text-sm text-muted-foreground">¿Necesitás acceso? Contactá al administrador.</p>
      </form>
    </>
  )
}
