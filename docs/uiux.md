# Rama `uiux`: mejoras visuales de AcademyNET

Os dejamos esta rama como regalo antes de la presentación. **Es opcional**: podéis fusionarla, coger solo lo que os guste o ignorarla.

## Qué cambia y por qué

- **Identidad propia**: logo, favicon y barra de navegación verde con acentos ámbar.
- **Cabeceras de página iguales en todas las secciones**, con un icono por sección, para que todo parezca un único producto.
- **Ilustraciones nuevas**: las imágenes de marcador de centros, cursos, exámenes y notas tenían marcas de agua de bancos de imágenes. Las hemos sustituido por ilustraciones en vuestra paleta **con los mismos nombres de archivo**, sin cambiar código ni datos.
- **Tarjetas de curso** con portada, niveles y estados como etiquetas, y el precio destacado.
- **Tablas, acordeones y botones** con la paleta del proyecto; login y registro con panel de marca; pie de página con contenido.

De paso: «Exámenes» lleva tilde en el menú, «Mis alumnos» es un enlace normal de la barra y el nivel y estado de los cursos salen en español. No se ha tocado ningún controlador, modelo, servicio ni dato.

## Archivos

- Nuevos: `wwwroot/css/uiux.css`, `wwwroot/images/brand/` (logo, favicon y SVG de las ilustraciones), `docs/uiux.md`.
- Modificados: `Views/Shared/_Layout.cshtml`, `Views/Account/Login.cshtml`, `Views/Account/Register.cshtml`, `Views/Courses/Index.cshtml` y los JPG `placeholder*.jpg` de `wwwroot/uploads/`.

Todo el estilo nuevo está en `uiux.css`: lo que no os convenza, se ajusta ahí.

## Cómo fusionarla

```bash
git checkout main && git pull && git merge origin/uiux
```

Si hay conflicto en `_Layout.cshtml`, conservad vuestra versión y añadid de nuevo la línea de `uiux.css`.
