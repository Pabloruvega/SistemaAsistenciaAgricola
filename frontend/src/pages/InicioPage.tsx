import { useAuth } from '@/auth/contextoAuth'
import { EstadoSistema } from '@/components/EstadoSistema'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'

/** Pantalla inicial después del login. En las fases siguientes muestra el resumen del productor. */
export function InicioPage() {
  const { usuario } = useAuth()
  const primerNombre = usuario?.nombreCompleto.split(' ')[0] ?? ''

  return (
    <div className="grid gap-6">
      <div>
        <h1 className="text-2xl font-semibold">Hola, {primerNombre}</h1>
        <p className="text-sm text-muted-foreground">Bienvenido al Sistema de Asistencia Agrícola.</p>
      </div>

      <Card className="max-w-md">
        <CardHeader>
          <CardTitle>Estado del sistema</CardTitle>
          <CardDescription>Conexión con la API y la base de datos.</CardDescription>
        </CardHeader>
        <CardContent>
          <EstadoSistema />
        </CardContent>
      </Card>
    </div>
  )
}
