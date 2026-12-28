import { useEffect, useState, type FormEvent } from 'react'
import { toast } from 'sonner'
import { useAuth } from '@/auth/contextoAuth'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { PreferenciasAlertas } from '@/components/clima/PreferenciasAlertas'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { AYUDA_CONTRASENA } from '@/lib/textos'
import { actualizarPerfil, cambiarContrasena, obtenerPerfil } from '@/services/perfilService'
import { NOMBRE_VISIBLE_ROL } from '@/types/usuario'

/** RF04 / HU-04: ver los datos propios, editar el nombre y cambiar la contraseña. HU-13: preferencias de alertas. */
export function PerfilPage() {
  return (
    <div className="grid gap-6">
      <EncabezadoPagina etiqueta="Cuenta" titulo="Mi perfil" />
      <div className="grid gap-6 md:grid-cols-2 md:items-start">
        <DatosPersonales />
        <CambioDeContrasena />
        <PreferenciasAlertas />
      </div>
    </div>
  )
}

function DatosPersonales() {
  const { usuario, actualizarUsuario } = useAuth()
  const [nombre, setNombre] = useState(usuario?.nombreCompleto ?? '')
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  // Trae los datos actualizados del servidor (por si el administrador los cambió desde otra sesión).
  useEffect(() => {
    let vigente = true
    obtenerPerfil()
      .then((perfil) => {
        if (!vigente) return
        actualizarUsuario(perfil)
        setNombre(perfil.nombreCompleto)
      })
      .catch(() => {
        // Si falla, se siguen mostrando los datos guardados en la sesión.
      })
    return () => {
      vigente = false
    }
  }, [actualizarUsuario])

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setGuardando(true)
    setError(null)
    try {
      const actualizado = await actualizarPerfil(nombre.trim())
      actualizarUsuario(actualizado)
      toast.success('Tus datos se guardaron correctamente.')
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setGuardando(false)
    }
  }

  if (!usuario) return null
  const sinCambios = nombre.trim() === usuario.nombreCompleto

  return (
    <Card>
      <CardHeader>
        <CardTitle>Datos personales</CardTitle>
        <CardDescription>El correo solo lo puede modificar un administrador.</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={guardar} className="grid gap-4" noValidate>
          {error && !error.campos.nombreCompleto && <Aviso tipo="error">{error.mensaje}</Aviso>}
          <CampoFormulario
            etiqueta="Nombre completo"
            autoComplete="name"
            value={nombre}
            onChange={(e) => setNombre(e.target.value)}
            error={error?.campos.nombreCompleto}
            required
          />
          <CampoFormulario etiqueta="Correo electrónico" type="email" value={usuario.email} disabled readOnly />
          <CampoFormulario etiqueta="Rol" value={NOMBRE_VISIBLE_ROL[usuario.rol]} disabled readOnly />
          <Button type="submit" disabled={guardando || sinCambios} className="justify-self-start">
            {guardando ? 'Guardando…' : 'Guardar cambios'}
          </Button>
        </form>
      </CardContent>
    </Card>
  )
}

function CambioDeContrasena() {
  const [actual, setActual] = useState('')
  const [nueva, setNueva] = useState('')
  const [confirmacion, setConfirmacion] = useState('')
  const [errorConfirmacion, setErrorConfirmacion] = useState<string>()
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setError(null)
    if (nueva !== confirmacion) {
      setErrorConfirmacion('Las contraseñas no coinciden.')
      return
    }
    setErrorConfirmacion(undefined)
    setGuardando(true)
    try {
      await cambiarContrasena(actual, nueva)
      setActual('')
      setNueva('')
      setConfirmacion('')
      toast.success('Tu contraseña se cambió correctamente.')
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setGuardando(false)
    }
  }

  const hayErroresDeCampo = error && Object.keys(error.campos).length > 0

  return (
    <Card>
      <CardHeader>
        <CardTitle>Cambiar contraseña</CardTitle>
        <CardDescription>{AYUDA_CONTRASENA}</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={guardar} className="grid gap-4" noValidate>
          {error && !hayErroresDeCampo && <Aviso tipo="error">{error.mensaje}</Aviso>}
          <CampoFormulario
            etiqueta="Contraseña actual"
            type="password"
            autoComplete="current-password"
            value={actual}
            onChange={(e) => setActual(e.target.value)}
            error={error?.campos.contrasenaActual}
            required
          />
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
          <Button type="submit" disabled={guardando} className="justify-self-start">
            {guardando ? 'Guardando…' : 'Cambiar contraseña'}
          </Button>
        </form>
      </CardContent>
    </Card>
  )
}
