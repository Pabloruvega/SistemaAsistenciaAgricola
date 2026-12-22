import { useId, useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { toast } from 'sonner'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { AYUDA_CONTRASENA } from '@/lib/textos'
import { registrarUsuario, type DatosNuevoUsuario } from '@/services/usuariosService'
import { NOMBRE_VISIBLE_ROL, ROLES, ROLES_ASIGNABLES, type Rol } from '@/types/usuario'

const VACIO: DatosNuevoUsuario = { nombreCompleto: '', email: '', contrasena: '', rol: ROLES.Productor }

/**
 * RF01 / HU-01: el Administrador (o el Super Administrador) registra un usuario.
 * La cuenta queda sin activar y el sistema le envía al usuario el enlace de activación por correo.
 */
export function RegistrarUsuarioPage() {
  const idRol = useId()
  const [datos, setDatos] = useState<DatosNuevoUsuario>(VACIO)
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  const cambiar = <K extends keyof DatosNuevoUsuario>(campo: K, valor: DatosNuevoUsuario[K]) =>
    setDatos((d) => ({ ...d, [campo]: valor }))

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setGuardando(true)
    setError(null)
    try {
      const nuevo = await registrarUsuario({ ...datos, nombreCompleto: datos.nombreCompleto.trim(), email: datos.email.trim() })
      toast.success(`Usuario registrado. Enviamos el enlace de activación a ${nuevo.email}.`)
      setDatos(VACIO)
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setGuardando(false)
    }
  }

  const hayErroresDeCampo = error && Object.keys(error.campos).length > 0

  return (
    <div className="grid gap-6">
      <div>
        <Link to="/usuarios" className="text-sm text-muted-foreground underline-offset-4 hover:underline">
          ← Volver a usuarios
        </Link>
        <h1 className="text-2xl font-semibold">Registrar usuario</h1>
      </div>
      <Card className="max-w-lg">
        <CardHeader>
          <CardTitle>Datos del nuevo usuario</CardTitle>
          <CardDescription>
            La cuenta queda pendiente hasta que el usuario la active con el enlace que recibe por correo.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={guardar} className="grid gap-4" noValidate>
            {/* 409 (correo ya registrado) y otros errores generales */}
            {error && !hayErroresDeCampo && <Aviso tipo="error">{error.mensaje}</Aviso>}

            <CampoFormulario
              etiqueta="Nombre completo"
              autoComplete="off"
              value={datos.nombreCompleto}
              onChange={(e) => cambiar('nombreCompleto', e.target.value)}
              error={error?.campos.nombreCompleto}
              required
            />
            <CampoFormulario
              etiqueta="Correo electrónico"
              type="email"
              autoComplete="off"
              value={datos.email}
              onChange={(e) => cambiar('email', e.target.value)}
              error={error?.campos.email}
              required
            />
            <CampoFormulario
              etiqueta="Contraseña inicial"
              type="password"
              autoComplete="new-password"
              value={datos.contrasena}
              onChange={(e) => cambiar('contrasena', e.target.value)}
              error={error?.campos.contrasena}
              ayuda={AYUDA_CONTRASENA}
              required
            />

            <div className="grid gap-1.5">
              <Label htmlFor={idRol}>Rol</Label>
              {/* Select nativo con el mismo estilo que los campos de shadcn/ui */}
              <select
                id={idRol}
                value={datos.rol}
                onChange={(e) => cambiar('rol', e.target.value as Rol)}
                aria-invalid={error?.campos.rol ? true : undefined}
                className="h-8 w-full rounded-lg border border-input bg-transparent px-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 aria-invalid:border-destructive"
              >
                {ROLES_ASIGNABLES.map((rol) => (
                  <option key={rol} value={rol}>
                    {NOMBRE_VISIBLE_ROL[rol]}
                  </option>
                ))}
              </select>
              {error?.campos.rol && <p className="text-xs text-destructive">{error.campos.rol}</p>}
            </div>

            <Button type="submit" disabled={guardando} className="justify-self-start">
              {guardando ? 'Registrando…' : 'Registrar usuario'}
            </Button>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
