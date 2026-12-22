import { useState, type FormEvent } from 'react'
import { Link, useSearchParams } from 'react-router'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { AYUDA_CONTRASENA } from '@/lib/textos'
import { restablecerContrasena } from '@/services/authService'

/** RF03 / HU-03: destino del enlace de recuperación (/restablecer-contrasena?token=...). */
export function RestablecerContrasenaPage() {
  const [parametros] = useSearchParams()
  const token = parametros.get('token')

  const [nueva, setNueva] = useState('')
  const [confirmacion, setConfirmacion] = useState('')
  const [errorConfirmacion, setErrorConfirmacion] = useState<string>()
  const [enviando, setEnviando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)
  const [listo, setListo] = useState(false)

  const enviar = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    // La única validación que hace el frontend: que las dos contraseñas coincidan.
    // La política de contraseñas la valida el backend, que es la fuente de verdad.
    if (nueva !== confirmacion) {
      setErrorConfirmacion('Las contraseñas no coinciden.')
      return
    }
    setErrorConfirmacion(undefined)
    setEnviando(true)
    try {
      await restablecerContrasena(token!, nueva)
      setListo(true)
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Elegí una contraseña nueva</CardTitle>
      </CardHeader>
      <CardContent>
        {!token ? (
          <div className="grid gap-4">
            <Aviso tipo="error">El enlace no es válido: le falta el código. Abrí el enlace completo que recibiste por correo.</Aviso>
            <Link to="/olvide-contrasena" className="text-center text-sm underline-offset-4 hover:underline">
              Pedir un enlace nuevo
            </Link>
          </div>
        ) : listo ? (
          <div className="grid gap-4">
            <Aviso tipo="exito">Tu contraseña se cambió correctamente.</Aviso>
            <Link to="/login" className={buttonVariants({ size: 'lg' })}>
              Ir a iniciar sesión
            </Link>
          </div>
        ) : (
          <form onSubmit={enviar} className="grid gap-4" noValidate>
            <CardDescription>{AYUDA_CONTRASENA}</CardDescription>
            {error && (
              <Aviso tipo="error">
                {error.mensaje}{' '}
                {error.estado === 422 && (
                  <Link to="/olvide-contrasena" className="font-medium underline">
                    Pedir un enlace nuevo
                  </Link>
                )}
              </Aviso>
            )}
            <CampoFormulario
              etiqueta="Contraseña nueva"
              type="password"
              autoComplete="new-password"
              value={nueva}
              onChange={(e) => setNueva(e.target.value)}
              error={error?.campos.nuevaContrasena}
              required
            />
            <CampoFormulario
              etiqueta="Repetí la contraseña nueva"
              type="password"
              autoComplete="new-password"
              value={confirmacion}
              onChange={(e) => setConfirmacion(e.target.value)}
              error={errorConfirmacion}
              required
            />
            <Button type="submit" size="lg" disabled={enviando}>
              {enviando ? 'Guardando…' : 'Guardar contraseña'}
            </Button>
          </form>
        )}
      </CardContent>
    </Card>
  )
}
