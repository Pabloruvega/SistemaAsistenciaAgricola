import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { UserPlus } from 'lucide-react'
import { toast } from 'sonner'
import { useAuth } from '@/auth/contextoAuth'
import { EncabezadoPagina } from '@/components/EncabezadoPagina'
import { Aviso } from '@/components/Aviso'
import { CampoFormulario } from '@/components/CampoFormulario'
import { Button, buttonVariants } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { interpretarError, type ErrorApi } from '@/lib/api'
import { cambiarEmailUsuario, listarUsuarios } from '@/services/usuariosService'
import { NOMBRE_VISIBLE_ROL, ROLES, type Usuario } from '@/types/usuario'

/**
 * Administración de usuarios (Administrador y Super Administrador):
 * listado y cambio de correo (RF04). Solo un Super Administrador puede cambiar el correo de otro.
 */
export function UsuariosPage() {
  const { usuario: actual, tieneRol } = useAuth()
  const [usuarios, setUsuarios] = useState<Usuario[] | null>(null)
  const [errorCarga, setErrorCarga] = useState<string | null>(null)
  const [editandoId, setEditandoId] = useState<number | null>(null)

  const cargar = useCallback(
    () =>
      listarUsuarios()
        .then((lista) => {
          setUsuarios(lista)
          setErrorCarga(null)
        })
        .catch((err) => setErrorCarga(interpretarError(err).mensaje)),
    [],
  )

  useEffect(() => {
    cargar()
  }, [cargar])

  const puedeEditar = (u: Usuario) => u.rol !== ROLES.SuperAdministrador || tieneRol(ROLES.SuperAdministrador)

  const alGuardar = (actualizado: Usuario) => {
    setUsuarios((lista) => lista?.map((u) => (u.id === actualizado.id ? actualizado : u)) ?? null)
    setEditandoId(null)
  }

  return (
    <div className="grid gap-6">
      <EncabezadoPagina
        etiqueta={usuarios ? `Administración · ${usuarios.length} ${usuarios.length === 1 ? 'usuario' : 'usuarios'}` : 'Administración'}
        titulo="Usuarios"
        acciones={
          <Link to="/usuarios/nuevo" className={buttonVariants()}>
            <UserPlus aria-hidden="true" />
            Registrar usuario
          </Link>
        }
      />

      {errorCarga && (
        <Aviso tipo="error">
          {errorCarga}{' '}
          <button
            type="button"
            onClick={() => {
              setErrorCarga(null)
              cargar()
            }}
            className="font-medium underline"
          >
            Reintentar
          </button>
        </Aviso>
      )}

      {!usuarios && !errorCarga && <p className="text-sm text-muted-foreground">Cargando usuarios…</p>}

      {usuarios && (
        <Card className="py-0">
          <CardContent className="overflow-x-auto px-0">
            <table className="w-full min-w-[640px] text-sm">
              <thead className="border-b bg-muted/50 text-left text-xs text-muted-foreground">
                <tr>
                  <th className="px-4 py-2.5 font-medium">Nombre</th>
                  <th className="px-4 py-2.5 font-medium">Correo</th>
                  <th className="px-4 py-2.5 font-medium">Rol</th>
                  <th className="px-4 py-2.5 font-medium">Estado</th>
                  <th className="px-4 py-2.5" aria-label="Acciones" />
                </tr>
              </thead>
              <tbody>
                {usuarios.map((u) => (
                  <FilaUsuario
                    key={u.id}
                    usuario={u}
                    esUsuarioActual={u.id === actual?.id}
                    puedeEditar={puedeEditar(u)}
                    editando={editandoId === u.id}
                    alEditar={() => setEditandoId(u.id)}
                    alCancelar={() => setEditandoId(null)}
                    alGuardar={alGuardar}
                  />
                ))}
              </tbody>
            </table>
          </CardContent>
        </Card>
      )}
    </div>
  )
}

interface PropsFila {
  usuario: Usuario
  esUsuarioActual: boolean
  puedeEditar: boolean
  editando: boolean
  alEditar: () => void
  alCancelar: () => void
  alGuardar: (u: Usuario) => void
}

function FilaUsuario({ usuario: u, esUsuarioActual, puedeEditar, editando, alEditar, alCancelar, alGuardar }: PropsFila) {
  return (
    <>
      <tr className="border-b last:border-0">
        <td className="px-4 py-3 font-medium">
          {u.nombreCompleto}
          {esUsuarioActual && <span className="ml-1.5 text-xs font-normal text-muted-foreground">(vos)</span>}
        </td>
        <td className="px-4 py-3">{u.email}</td>
        <td className="px-4 py-3">{NOMBRE_VISIBLE_ROL[u.rol] ?? u.rol}</td>
        <td className="px-4 py-3">
          {u.emailConfirmado ? (
            <span className="rounded-full bg-exito px-2.5 py-0.5 text-xs font-semibold text-exito-foreground">Activa</span>
          ) : (
            <span className="rounded-full bg-advertencia px-2.5 py-0.5 text-xs font-semibold text-advertencia-foreground">Sin activar</span>
          )}
        </td>
        <td className="px-4 py-3 text-right">
          {puedeEditar && !editando && (
            <Button variant="outline" size="sm" onClick={alEditar}>
              Cambiar correo
            </Button>
          )}
        </td>
      </tr>
      {editando && (
        <tr className="border-b bg-muted/30">
          <td colSpan={5} className="px-4 py-4">
            <FormCambioCorreo usuario={u} alCancelar={alCancelar} alGuardar={alGuardar} />
          </td>
        </tr>
      )}
    </>
  )
}

function FormCambioCorreo({ usuario, alCancelar, alGuardar }: { usuario: Usuario; alCancelar: () => void; alGuardar: (u: Usuario) => void }) {
  const [email, setEmail] = useState(usuario.email)
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState<ErrorApi | null>(null)

  const guardar = async (e: FormEvent) => {
    e.preventDefault()
    setGuardando(true)
    setError(null)
    try {
      const actualizado = await cambiarEmailUsuario(usuario.id, email.trim())
      toast.success(
        usuario.emailConfirmado
          ? 'Correo actualizado.'
          : `Correo actualizado. Enviamos un nuevo enlace de activación a ${actualizado.email}.`,
      )
      alGuardar(actualizado)
    } catch (err) {
      setError(interpretarError(err))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form onSubmit={guardar} className="grid max-w-md gap-3" noValidate>
      {error && !error.campos.nuevoEmail && <Aviso tipo="error">{error.mensaje}</Aviso>}
      <CampoFormulario
        etiqueta={`Nuevo correo de ${usuario.nombreCompleto}`}
        type="email"
        autoComplete="off"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        error={error?.campos.nuevoEmail}
        ayuda={usuario.emailConfirmado ? undefined : 'La cuenta no está activada: se enviará un enlace nuevo al correo corregido.'}
        autoFocus
        required
      />
      <div className="flex gap-2">
        <Button type="submit" size="sm" disabled={guardando || email.trim() === usuario.email}>
          {guardando ? 'Guardando…' : 'Guardar'}
        </Button>
        <Button type="button" variant="ghost" size="sm" onClick={alCancelar} disabled={guardando}>
          Cancelar
        </Button>
      </div>
    </form>
  )
}
