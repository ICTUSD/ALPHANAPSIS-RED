const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright-core');
const pptxgen = require('pptxgenjs');
let pptx;

const baseUrl = process.env.BANCO_URL || 'http://localhost:25177';
const username = process.env.BANCO_USER;
const password = process.env.BANCO_PASSWORD;
const chromePath = process.env.CHROME_PATH || 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
const outputDir = path.join(__dirname, 'captures');
const outputFile = path.resolve(__dirname, '..', '..', 'Presentacion_Banco_de_Sangre_V2_Honorio_Delgado_Actualizada.pptx');

if (!username || !password) {
  throw new Error('Faltan las credenciales de sesión en las variables BANCO_USER y BANCO_PASSWORD.');
}

fs.mkdirSync(outputDir, { recursive: true });

const screens = [
  { id: 'login', route: '/Login/Index', title: 'Acceso seguro', caption: 'Inicio de sesión institucional con una experiencia clara y accesible.' },
  { id: 'dashboard', route: '/Mantenimiento/Bienvenido', title: 'Panel de control', caption: 'Acceso rápido a los módulos y sus indicadores operativos diarios.' },
  { id: 'postulantes', route: '/Postulante/RegistroPostHD', title: 'Postulantes y evaluación', caption: 'Registro clínico, clasificación y trazabilidad del donante desde su ingreso.' },
  { id: 'receptores', route: '/Receptor/ReceptorHD', title: 'Gestión de receptores', caption: 'Búsqueda y ficha clínica moderna para atender solicitudes transfusionales.' },
  { id: 'extraccion', route: '/BSAnalisis/ExtraccionHD', title: 'Extracción', caption: 'Bandeja de trabajo que diferencia claramente los pendientes de extracción.' },
  { id: 'tamizaje', route: '/BSAnalisis/TamizajeHD', title: 'Tamizaje', caption: 'Seguimiento de muestras extraídas y resultados pendientes de procesamiento.' },
  { id: 'fraccionamiento', route: '/BSAnalisis/FraccionamientoHD', title: 'Fraccionamiento', caption: 'Procesamiento de unidades y hemocomponentes con control por etapa.' },
  { id: 'almacen', route: '/BSAnalisis/AlmacenamientoHD', title: 'Almacenamiento y etiquetas', caption: 'Control de existencias, acciones por unidad e impresión térmica mejorada.' },
  { id: 'compatibilidad', route: '/PruebaCompatibilidad/Index', title: 'Compatibilidad', caption: 'Validación de pruebas y seguimiento previo a la entrega de hemocomponentes.' },
  { id: 'salida', route: '/BSAnalisis/SalidaHemocomponenteHD', title: 'Salida de hemocomponentes', caption: 'Validaciones obligatorias y alertas visibles antes de registrar la entrega.' },
  { id: 'trazabilidad', route: '/Trazabilidad/TrazabilidadHD', title: 'Trazabilidad integral', caption: 'Consulta consolidada de receptor, donantes, salidas, devoluciones y ruta de la unidad.' },
  { id: 'estadisticas', route: '/Reportes/EstadisticaPronahebas', title: 'Estadística PRONAHEBAS', caption: 'Indicadores por período, producción, tamizaje y uso de hemocomponentes.' },
  { id: 'mantenimiento', route: '/Mantenimiento/CentroMantenimiento', title: 'Administración y permisos', caption: 'Catálogos, usuarios y permisos para una operación segura y gobernada.' }
];

async function captureScreens() {
  const browser = await chromium.launch({
    executablePath: chromePath,
    headless: true,
    args: ['--disable-gpu', '--no-first-run', '--disable-notifications']
  });
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });
  page.setDefaultTimeout(20000);

  await page.goto(baseUrl + '/Login/Index', { waitUntil: 'networkidle' });
  await page.screenshot({ path: path.join(outputDir, 'login.png'), fullPage: false });
  await page.locator('#txtUsername').fill(username);
  await page.locator('#txtPassword').fill(password);
  await Promise.all([
    page.waitForURL('**/Mantenimiento/Bienvenido', { timeout: 20000 }),
    page.locator('#btnIngresar').click()
  ]);
  await page.waitForTimeout(1800);

  if (process.env.SPECIAL_ONLY !== '1') {
    for (const screen of screens.slice(1)) {
      const target = baseUrl + screen.route;
      try {
        await page.goto(target, { waitUntil: 'domcontentloaded' });
        await page.waitForTimeout(2200);
        await page.screenshot({ path: path.join(outputDir, screen.id + '.png'), fullPage: false });
      } catch (error) {
        console.warn('No se pudo capturar ' + screen.route + ': ' + error.message);
      }
    }
  }

  // Captura del estado visible durante la consulta automática de documento.
  await page.goto(baseUrl + '/Receptor/ReceptorHD', { waitUntil: 'domcontentloaded' });
  await page.waitForTimeout(1500);
  await page.evaluate(() => {
    $('#view_list').hide();
    $('#view_register').show();
    MostrarSeccionReceptor('identificacion', false);
  });
  await page.waitForTimeout(500);
  await page.locator('#txtNumeroDocumento').fill('12345678');
  await page.evaluate(() => {
    EstablecerEstadoBusquedaDocumentoReceptor('loading', 'Consultando RENIEC y registros internos...');
  });
  await page.screenshot({ path: path.join(outputDir, 'receptor-reniec.png'), fullPage: false });

  // Capturas del detalle y de la ruta expandida de Trazabilidad.
  await page.goto(baseUrl + '/Trazabilidad/TrazabilidadHD', { waitUntil: 'domcontentloaded' });
  await page.waitForTimeout(2200);
  const traceAction = page.locator('.trazabilidad-row-action').first();
  await traceAction.waitFor({ state: 'visible', timeout: 15000 });
  await Promise.all([
    page.waitForURL('**/Trazabilidad/TrazabilidadDetalle**', { timeout: 15000 }),
    traceAction.click()
  ]);
  await page.waitForTimeout(1800);
  await page.screenshot({ path: path.join(outputDir, 'trazabilidad-detalle.png'), fullPage: false });
  const integralAction = page.locator('.trace-integral-button').first();
  await integralAction.waitFor({ state: 'visible', timeout: 15000 });
  await integralAction.click();
  await page.waitForTimeout(500);
  await page.screenshot({ path: path.join(outputDir, 'trazabilidad-ruta.png'), fullPage: false });
  await browser.close();
}

function getPngSize(imagePath) {
  const data = fs.readFileSync(imagePath);
  return { width: data.readUInt32BE(16), height: data.readUInt32BE(20) };
}

function addHeader(slide, title, subtitle) {
  slide.background = { color: 'F5F9FC' };
  slide.addShape(pptx.ShapeType.rect, { x: 0, y: 0, w: 13.333, h: 0.18, fill: { color: '129CB8' }, line: { color: '129CB8' } });
  slide.addText(title, { x: 0.55, y: 0.34, w: 8.8, h: 0.38, fontFace: 'Aptos Display', fontSize: 22, bold: true, color: '073A64', margin: 0 });
  slide.addText(subtitle, { x: 0.55, y: 0.77, w: 11.7, h: 0.28, fontFace: 'Aptos', fontSize: 9.5, color: '63809A', margin: 0 });
  slide.addShape(pptx.ShapeType.line, { x: 0.55, y: 1.14, w: 12.18, h: 0, line: { color: 'D5E5ED', width: 1 } });
  slide.addText('Hospital Regional Honorio Delgado Espinoza · Banco de Sangre', { x: 7.8, y: 7.1, w: 4.9, h: 0.2, align: 'right', fontFace: 'Aptos', fontSize: 7.5, color: '7C94A7', margin: 0 });
}

function addScreenshot(slide, img, x, y, w, h) {
  const size = getPngSize(img);
  const scale = Math.min(w / size.width, h / size.height);
  const imageW = size.width * scale;
  const imageH = size.height * scale;
  const imageX = x + (w - imageW) / 2;
  const imageY = y + (h - imageH) / 2;
  slide.addShape(pptx.ShapeType.roundRect, { x: imageX - 0.04, y: imageY - 0.04, w: imageW + 0.08, h: imageH + 0.08, rectRadius: 0.06, fill: { color: 'FFFFFF', transparency: 0 }, line: { color: 'C7DCE7', width: 1 }, shadow: { type: 'outer', color: 'A6BAC8', opacity: 0.16, blur: 1, angle: 45, distance: 1 } });
  slide.addImage({ path: img, x: imageX, y: imageY, w: imageW, h: imageH });
}

function addNarrative(slide, heading, body, bullets) {
  slide.addText(heading, { x: 9.36, y: 1.45, w: 3.25, h: 0.38, fontFace: 'Aptos Display', fontSize: 17, bold: true, color: '0E5579', margin: 0 });
  slide.addText(body, { x: 9.36, y: 1.95, w: 3.12, h: 0.72, fontFace: 'Aptos', fontSize: 10.5, color: '4E667B', breakLine: false, margin: 0.02, valign: 'top' });
  const bulletText = bullets.map(item => ({ text: item, options: { bullet: { indent: 12 }, hanging: 3 } }));
  slide.addText(bulletText, { x: 9.4, y: 2.95, w: 3.0, h: 2.4, fontFace: 'Aptos', fontSize: 10, color: '244E68', breakLine: true, paraSpaceAfterPt: 11, margin: 0.02, valign: 'top' });
  slide.addShape(pptx.ShapeType.roundRect, { x: 9.36, y: 5.72, w: 2.45, h: 0.48, rectRadius: 0.06, fill: { color: 'E3F7FA' }, line: { color: '9DDDE7', width: 0.6 } });
  slide.addText('Versión 2 · mejora continua', { x: 9.5, y: 5.86, w: 2.18, h: 0.16, align: 'center', fontFace: 'Aptos', fontSize: 8.5, color: '14758A', bold: true, margin: 0 });
}

function addFeatureSlide(pptx, title, subtitle, screen, narrative, bullets) {
  const slide = pptx.addSlide();
  addHeader(slide, title, subtitle);
  const imagePath = path.join(outputDir, screen + '.png');
  if (fs.existsSync(imagePath)) addScreenshot(slide, imagePath, 0.55, 1.45, 8.35, 5.22);
  addNarrative(slide, narrative.heading, narrative.body, bullets);
  return slide;
}

function addPairSlide(pptx, title, subtitle, left, right, leftText, rightText) {
  const slide = pptx.addSlide();
  addHeader(slide, title, subtitle);
  const leftImg = path.join(outputDir, left + '.png');
  const rightImg = path.join(outputDir, right + '.png');
  if (fs.existsSync(leftImg)) addScreenshot(slide, leftImg, 0.55, 1.55, 5.95, 3.72);
  if (fs.existsSync(rightImg)) addScreenshot(slide, rightImg, 6.82, 1.55, 5.95, 3.72);
  slide.addShape(pptx.ShapeType.roundRect, { x: 0.55, y: 5.64, w: 5.95, h: 0.93, rectRadius: 0.06, fill: { color: 'EAF7FA' }, line: { color: 'BDE4EA', width: 0.6 } });
  slide.addShape(pptx.ShapeType.roundRect, { x: 6.82, y: 5.64, w: 5.95, h: 0.93, rectRadius: 0.06, fill: { color: 'EEF4FC' }, line: { color: 'C6DAEE', width: 0.6 } });
  slide.addText(leftText, { x: 0.8, y: 5.89, w: 5.43, h: 0.4, fontFace: 'Aptos', fontSize: 10, color: '27556C', align: 'center', valign: 'mid', margin: 0 });
  slide.addText(rightText, { x: 7.07, y: 5.89, w: 5.43, h: 0.4, fontFace: 'Aptos', fontSize: 10, color: '27556C', align: 'center', valign: 'mid', margin: 0 });
}

function buildPresentation() {
  pptx = new pptxgen();
  pptx.layout = 'LAYOUT_WIDE';
  pptx.author = 'Banco de Sangre - Hospital Regional Honorio Delgado Espinoza';
  pptx.company = 'Hospital Regional Honorio Delgado Espinoza';
  pptx.subject = 'Presentación de la versión 2 del sistema Banco de Sangre';
  pptx.title = 'Banco de Sangre · Versión 2';
  pptx.lang = 'es-PE';
  pptx.theme = { headFontFace: 'Aptos Display', bodyFontFace: 'Aptos', lang: 'es-PE' };

  const cover = pptx.addSlide();
  cover.background = { color: '073A64' };
  cover.addShape(pptx.ShapeType.rect, { x: 0, y: 0, w: 13.333, h: 7.5, fill: { color: '073A64' }, line: { color: '073A64' } });
  cover.addShape(pptx.ShapeType.arc, { x: 8.3, y: -1.3, w: 6.4, h: 6.4, adjustPoint: 0.3, line: { color: '14A8BF', transparency: 60, width: 12 }, adjust: 0.3 });
  cover.addShape(pptx.ShapeType.arc, { x: 8.9, y: 2.3, w: 5.2, h: 5.2, adjustPoint: 0.3, line: { color: '7BE0DD', transparency: 72, width: 8 }, adjust: 0.3 });
  cover.addText('Banco de Sangre', { x: 0.72, y: 1.38, w: 6.8, h: 0.7, fontFace: 'Aptos Display', fontSize: 35, bold: true, color: 'FFFFFF', margin: 0 });
  cover.addText('Versión 2 · Transformación del flujo operativo y la trazabilidad', { x: 0.75, y: 2.2, w: 6.25, h: 0.75, fontFace: 'Aptos', fontSize: 18, color: 'BFEAF0', margin: 0, breakLine: false });
  cover.addShape(pptx.ShapeType.line, { x: 0.75, y: 3.2, w: 2.15, h: 0, line: { color: '29C1CF', width: 2.2 } });
  cover.addText('Hospital Regional Honorio Delgado Espinoza\nArequipa · 2026', { x: 0.75, y: 3.55, w: 4.4, h: 0.7, fontFace: 'Aptos', fontSize: 15, color: 'FFFFFF', margin: 0, breakLine: true });
  const coverImg = path.join(outputDir, 'dashboard.png');
  if (fs.existsSync(coverImg)) {
    cover.addShape(pptx.ShapeType.roundRect, { x: 7.2, y: 1.12, w: 5.45, h: 4.55, rectRadius: 0.09, fill: { color: 'FFFFFF', transparency: 4 }, line: { color: 'A5E9EE', width: 1 } });
    addScreenshot(cover, coverImg, 7.37, 1.28, 5.1, 4.23);
  }
  cover.addText('Presentación institucional', { x: 0.75, y: 6.77, w: 3, h: 0.22, fontFace: 'Aptos', fontSize: 9, color: '8ED9E2', margin: 0 });

  addFeatureSlide(pptx, '01. Acceso seguro y experiencia de inicio', 'Una entrada clara para usuarios autorizados del Banco de Sangre.', 'login',
    { heading: 'Acceso institucional', body: 'Pantalla de inicio renovada, preparada para guiar al personal al sistema con mayor claridad.', },
    ['Diseño alineado a la identidad del Hospital.', 'Validación de credenciales y mensajes visibles.', 'Base para un acceso controlado por permisos.']);

  addFeatureSlide(pptx, '02. Panel de control operativo', 'El inicio reúne los módulos autorizados y los indicadores relevantes del día.', 'dashboard',
    { heading: 'Visión inmediata', body: 'Cada perfil visualiza únicamente los módulos que tiene habilitados y sus pendientes de operación.', },
    ['Tarjetas ordenadas según el flujo de banco de sangre.', 'Indicadores diarios y pendientes por bandeja.', 'Módulos sin permiso ocultos del inicio.']);

  addPairSlide(pptx, '03. Captación y atención clínica', 'El proceso inicia con el postulante y continúa con la gestión segura del receptor.', 'postulantes', 'receptores',
    'Postulante: evaluación, clasificación y datos clínicos en una ficha organizada.',
    'Receptor: búsqueda por DNI, nombre, código o historia clínica; ficha modernizada.');

  addFeatureSlide(pptx, '04. Consulta automática RENIEC', 'Identificación del receptor con búsqueda documental desde una ficha clínica compacta.', 'receptor-reniec',
    { heading: 'Datos con menos digitación', body: 'Al consultar el DNI, el sistema muestra el estado de consulta y completa los datos disponibles de forma asistida.', },
    ['Tipo de documento DNI seleccionado para agilizar el ingreso.', 'Indicador de consulta RENIEC y registros internos.', 'Búsqueda integrada al registro, sin abrir pantallas adicionales.']);

  addPairSlide(pptx, '05. Extracción y tamizaje', 'Bandejas operativas diferenciadas para no confundir las etapas del proceso.', 'extraccion', 'tamizaje',
    'Extracción: identifica los donantes aptos pendientes de registrar su unidad.',
    'Tamizaje: muestra exclusivamente las unidades extraídas pendientes de resultado.');

  addPairSlide(pptx, '06. Procesamiento y almacenamiento', 'Continuidad del flujo desde la preparación de componentes hasta su custodia.', 'fraccionamiento', 'almacen',
    'Fraccionamiento: procesamiento controlado por unidad y hemocomponente.',
    'Almacenamiento: existencias, acciones operativas e impresión térmica de etiquetas.');

  addPairSlide(pptx, '07. Seguridad antes de la transfusión', 'Compatibilidad y entrega con validaciones obligatorias.', 'compatibilidad', 'salida',
    'Compatibilidad: consulta y registro de pruebas previas a la transfusión.',
    'Salida: validación de datos obligatorios y alertas visibles para evitar omisiones.');

  addFeatureSlide(pptx, '08. Trazabilidad integral del hemocomponente', 'Visibilidad del recorrido de cada unidad asociada al receptor.', 'trazabilidad',
    { heading: 'Seguimiento completo', body: 'La consulta reúne información de donantes, salidas, devoluciones, compatibilidad y las etapas de la unidad.', },
    ['Diseño de lectura rápida con detalle desplegable.', 'Información de receptor en un panel compacto.', 'Ruta operacional: extracción, tamizaje, fraccionamiento, almacenamiento y salida.']);

  addFeatureSlide(pptx, '09. Detalle del receptor y sus unidades', 'La trazabilidad abre una vista completa, no un modal, para trabajar con mayor espacio.', 'trazabilidad-detalle',
    { heading: 'Consulta centrada en el receptor', body: 'La vista divide la información clínica del receptor y el historial de sus hemocomponentes en una estructura 30/70.', },
    ['Datos completos del receptor en el panel izquierdo.', 'Salidas, devoluciones, donantes y pruebas vinculadas al lado derecho.', 'Acceso por acción “Ver trazabilidad” desde la lista.']);

  addFeatureSlide(pptx, '10. Ruta expandida de cada unidad', 'Detalle visual de los eventos que forman el recorrido del hemocomponente.', 'trazabilidad-ruta',
    { heading: 'Historia verificable', body: 'Cada unidad puede desplegar su recorrido operativo sin salir de la vista: quién, cuándo y en qué etapa intervino.', },
    ['Extracción, tamizaje, fraccionamiento y almacenamiento.', 'Compatibilidad y salida vinculadas al receptor.', 'Información desplegable y compacta para múltiples registros.']);

  addFeatureSlide(pptx, '11. Estadística PRONAHEBAS', 'Reportería operativa por período para apoyar la gestión y toma de decisiones.', 'estadisticas',
    { heading: 'Indicadores con contexto', body: 'Panel gráfico conectado a los procedimientos de reporte para presentar producción, tamizaje y uso de hemocomponentes.', },
    ['Selección de año y mes con consulta automática.', 'Gráficas interactivas y leyendas seleccionables.', 'Uso de hemocomponentes por grupo de edad y modalidad.']);

  addFeatureSlide(pptx, '12. Administración, usuarios y permisos', 'Gobierno de catálogos y accesos para una operación segura.', 'mantenimiento',
    { heading: 'Control institucional', body: 'El centro de mantenimiento organiza los catálogos que respaldan la atención, donación y procesamiento.', },
    ['Gestión de usuarios y permisos por módulo.', 'Navegación y tarjetas protegidas según autorización.', 'Catálogos operativos centralizados.']);

  const improvements = pptx.addSlide();
  addHeader(improvements, '13. Mejoras clave implementadas en la versión 2', 'Una experiencia más segura, clara y orientada al flujo real del Banco de Sangre.');
  const improvementsList = [
    ['Diseño unificado', 'Pantallas modernizadas, componentes visuales coherentes y formularios más compactos.'],
    ['Alertas visibles', 'Notificaciones tipo Swal en la parte superior derecha para éxito, advertencia y error.'],
    ['Validación operativa', 'Campos obligatorios y validaciones reforzadas antes de registrar salidas.'],
    ['Permisos reforzados', 'Módulos, tarjetas y rutas visibles únicamente para perfiles autorizados.'],
    ['Indicadores precisos', 'Extracción y Tamizaje distinguen pendientes reales del día según su etapa.'],
    ['Trazabilidad ampliada', 'Más detalle de donantes, receptor, compatibilidad y movimientos de la unidad.']
  ];
  improvementsList.forEach((item, index) => {
    const col = index % 2;
    const row = Math.floor(index / 2);
    const x = 0.65 + col * 6.15;
    const y = 1.5 + row * 1.58;
    improvements.addShape(pptx.ShapeType.roundRect, { x, y, w: 5.72, h: 1.2, rectRadius: 0.06, fill: { color: col ? 'EDF6FB' : 'E8F8F8' }, line: { color: col ? 'BFD7E8' : 'B8E4E0', width: 0.8 } });
    improvements.addShape(pptx.ShapeType.ellipse, { x: x + 0.22, y: y + 0.3, w: 0.55, h: 0.55, fill: { color: col ? '2D89B5' : '169D9F' }, line: { color: col ? '2D89B5' : '169D9F' } });
    improvements.addText(String(index + 1).padStart(2, '0'), { x: x + 0.22, y: y + 0.45, w: 0.55, h: 0.13, fontFace: 'Aptos', fontSize: 7.5, bold: true, color: 'FFFFFF', align: 'center', margin: 0 });
    improvements.addText(item[0], { x: x + 0.95, y: y + 0.23, w: 4.5, h: 0.25, fontFace: 'Aptos Display', fontSize: 13, bold: true, color: '114F6E', margin: 0 });
    improvements.addText(item[1], { x: x + 0.95, y: y + 0.58, w: 4.47, h: 0.4, fontFace: 'Aptos', fontSize: 9.2, color: '547083', margin: 0 });
  });

  const close = pptx.addSlide();
  close.background = { color: 'F4FAFC' };
  close.addShape(pptx.ShapeType.rect, { x: 0, y: 0, w: 13.333, h: 0.2, fill: { color: '129CB8' }, line: { color: '129CB8' } });
  close.addText('Banco de Sangre · Versión 2', { x: 0.75, y: 1.38, w: 6.8, h: 0.55, fontFace: 'Aptos Display', fontSize: 29, bold: true, color: '073A64', margin: 0 });
  close.addText('Un sistema más claro, seguro y trazable para acompañar cada etapa de atención y donación.', { x: 0.77, y: 2.15, w: 7.3, h: 0.55, fontFace: 'Aptos', fontSize: 16, color: '51758A', margin: 0 });
  close.addShape(pptx.ShapeType.roundRect, { x: 0.77, y: 3.25, w: 5.65, h: 1.15, rectRadius: 0.08, fill: { color: 'DDF4F6' }, line: { color: 'A4DFE5', width: 1 } });
  close.addText('Hospital Regional Honorio Delgado Espinoza\nBanco de Sangre', { x: 1.1, y: 3.57, w: 5.0, h: 0.48, align: 'center', fontFace: 'Aptos Display', fontSize: 16, bold: true, color: '087087', margin: 0, breakLine: true });
  close.addText('Gracias', { x: 8.5, y: 3.05, w: 3.5, h: 0.8, fontFace: 'Aptos Display', fontSize: 40, bold: true, color: '129CB8', align: 'center', margin: 0 });
  close.addText('Presentación institucional · 2026', { x: 8.7, y: 4.02, w: 3.1, h: 0.25, fontFace: 'Aptos', fontSize: 11, color: '6E8A9C', align: 'center', margin: 0 });

  return pptx.writeFile({ fileName: outputFile });
}

(async () => {
  if (process.env.SKIP_CAPTURE !== '1') await captureScreens();
  await buildPresentation();
  console.log(outputFile);
})();
