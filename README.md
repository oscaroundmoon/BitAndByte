# Bit & Byte

Juego cooperativo de plataformas 2D para dos jugadores (Unity 6, URP 2D).
Bit (la chispa, ligera) y Byte (el golem, pesado) se necesitan para pasar cada nivel.

- **Versión de Unity:** 6000.6.7f1 (`ProjectSettings/ProjectVersion.txt`)
- **Escenas:** `Assets/Scenes` (Menu, Nivel1, Nivel2, Nivel3)
- **Código:** `Assets/Scripts`

## Cómo abrir el proyecto

1. Instala Unity Hub y la versión **6000.6.7f1**.
2. Clona el repositorio: `git clone <url-del-repo>`
3. En Unity Hub: *Add → Add project from disk* y elige la carpeta clonada.
4. La primera vez Unity genera `Library/` (tarda unos minutos; no se sube a git).

## Cómo trabajar en equipo (reglas para no pisarnos)

- **Antes de empezar:** `git pull`.
- **Al terminar algo:** `git add -A`, `git commit -m "qué hiciste"`, `git push`.
- **Una escena (`Nivel1/2/3.unity`) la edita una sola persona a la vez.** Los conflictos en escenas son difíciles de resolver. Avísense por chat quién está en cuál.
- Los scripts (`.cs`) se pueden editar en paralelo sin problema; los conflictos son de texto normal.
- Siempre suban los `.meta` junto con su archivo (Unity los necesita).
- No subimos `Library/`, `Temp/`, `Logs/`, `UserSettings/` ni los `.csproj/.sln` (están en `.gitignore`).
- Antes de hacer `git pull`, guarda en Unity (Ctrl+S) o ciérralo, para que no pise cambios sin guardar.

## Controles

| | Bit | Byte |
|---|---|---|
| Mover | A / D | Flechas izquierda / derecha |
| Saltar | W | Flecha arriba |
| Ataque | F (descarga) | Ctrl derecho (golpe) |
| Acción | E | Shift derecho |

ESC pausa el juego. H abre "Cómo jugar" desde el menú.

## Créditos

Created by Oscar Manuel Valdes and Javier Enrique Morales Lopez.
