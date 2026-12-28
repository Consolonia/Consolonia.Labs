// Glue between Consolonia.Browser and xterm.js. Loaded by BrowserInterop from an embedded resource.
// The page creates the terminal and registers it before starting .NET:
//   globalThis.consolonia = { terminal, fitAddon, imageAddon };
// imageAddon is optional: with @xterm/addon-image loaded, images are sent as sixel.

let term = null;
let fit = null;

function host() {
    const h = globalThis.consolonia;
    if (!h || !h.terminal)
        throw new Error("Consolonia.Browser: set globalThis.consolonia = { terminal, fitAddon } before starting .NET");
    return h;
}

export function fitTerminal() {
    const h = host();
    term = h.terminal;
    fit = h.fitAddon ?? null;
    try {
        fit?.fit();
    } catch {
        // the terminal element is not laid out yet; the resize observer fits it later
    }
}

export function getCols() {
    return term.cols;
}

export function getRows() {
    return term.rows;
}

export function supportsSixel() {
    return !!host().imageAddon;
}

// The cell size in CSS pixels, which is what a sixel image's pixels are drawn at. 0 when not laid out yet.
export function getCellWidth() {
    const screen = term.element?.querySelector(".xterm-screen");
    return screen && term.cols ? screen.clientWidth / term.cols : 0;
}

export function getCellHeight() {
    const screen = term.element?.querySelector(".xterm-screen");
    return screen && term.rows ? screen.clientHeight / term.rows : 0;
}

let imageCell = null;

// Images arrive sized for width x height cells, but a real cell can be a fraction larger (8.67px at 150% display
// scaling). addon-image would draw them unscaled, leaving gaps, so tell it the size they were made for and stretch
// each piece to its cells. This uses private members of the addon.
export function setImageCellSize(width, height) {
    const storage = host().imageAddon?._storage;
    const renderer = storage?._renderer;
    if (!renderer?.draw || !storage.addImage) {
        if (host().imageAddon)
            console.warn("Consolonia.Browser: unknown addon-image version, images may not fill their cells");
        return;
    }

    const patched = imageCell !== null;
    imageCell = { width, height };
    if (patched)
        return;

    const addImage = storage.addImage;
    storage.addImage = image => {
        Object.defineProperty(renderer, "cellSize", { value: imageCell, configurable: true });
        try {
            return addImage.call(storage, image);
        } finally {
            delete renderer.cellSize; // back to the prototype's getter
        }
    };

    renderer.draw = (spec, tile, col, row, count = 1) => {
        const cell = renderer.cellSize;
        if (!renderer._ctx || cell.width <= 0 || cell.height <= 0)
            return;

        const image = spec.orig;
        const from = spec.origCellSize;
        const columns = Math.ceil(image.width / from.width);
        const sx = (tile % columns) * from.width;
        const sy = Math.floor(tile / columns) * from.height;
        // both edges are rounded the same way for every piece, so neighbours meet without a gap or an overlap
        const left = Math.round(col * cell.width);
        const top = Math.round(row * cell.height);
        renderer._ctx.drawImage(
            image,
            sx, sy, Math.min(count * from.width, image.width - sx), Math.min(from.height, image.height - sy),
            left, top, Math.round((col + count) * cell.width) - left, Math.round((row + 1) * cell.height) - top);
    };
}

export function attach(onData, onResize) {
    term.onData(onData);
    term.onResize(e => onResize(e.cols, e.rows));
    term.onTitleChange(title => document.title = title);

    if (fit) {
        const refit = () => {
            try {
                fit.fit();
            } catch {
            }
        };
        new ResizeObserver(refit).observe(term.element.parentElement ?? term.element);
    }

    term.focus();
}

export function write(text) {
    term.write(text);
}

export function setPointerShape(shape) {
    if (term?.element)
        term.element.style.cursor = shape;
}

// Dispatcher: a MessageChannel post runs on the next task without setTimeout's 4ms clamping.
let signalCallback = null;
const signalChannel = new MessageChannel();
signalChannel.port1.onmessage = () => signalCallback?.();

export function setSignalCallback(callback) {
    signalCallback = callback;
}

export function signal() {
    signalChannel.port2.postMessage(0);
}

let timerCallback = null;
let timerId = 0;

export function setTimerCallback(callback) {
    timerCallback = callback;
}

export function setTimer(delayMs) {
    clearTimeout(timerId);
    timerId = setTimeout(() => {
        timerId = 0;
        timerCallback?.();
    }, delayMs);
}

export function clearTimer() {
    clearTimeout(timerId);
    timerId = 0;
}

// Render timer: animation frames, thinned out to the requested rate.
let frameCallback = null;
let frameId = 0;
let frameInterval = 0;
let lastFrame = -Infinity;

function onFrame(time) {
    frameId = requestAnimationFrame(onFrame);
    // 1ms slack, so a 30fps request on a 60Hz display ticks every other frame and not every third
    if (time - lastFrame >= frameInterval - 1) {
        lastFrame = time;
        frameCallback?.(time);
    }
}

export function startFrames(callback, fps) {
    frameCallback = callback;
    frameInterval = 1000 / fps;
    if (!frameId)
        frameId = requestAnimationFrame(onFrame);
}

export function stopFrames() {
    cancelAnimationFrame(frameId);
    frameId = 0;
    frameCallback = null;
}
