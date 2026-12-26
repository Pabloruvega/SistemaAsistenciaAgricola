import { Moon, Sun } from 'lucide-react'
import { useTheme } from 'next-themes'
import { Button } from '@/components/ui/button'

/**
 * Cambia entre modo claro y oscuro. La elección se guarda en el navegador (clave "saa.tema");
 * si el usuario nunca eligió, se respeta la preferencia del sistema operativo.
 */
export function BotonTema({ className }: { className?: string }) {
  const { resolvedTheme, setTheme } = useTheme()
  const oscuro = resolvedTheme === 'dark'
  const texto = oscuro ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'

  return (
    <Button
      type="button"
      variant="outline"
      size="icon"
      className={className}
      onClick={() => setTheme(oscuro ? 'light' : 'dark')}
      aria-label={texto}
      title={texto}
    >
      {oscuro ? <Sun aria-hidden="true" /> : <Moon aria-hidden="true" />}
    </Button>
  )
}
