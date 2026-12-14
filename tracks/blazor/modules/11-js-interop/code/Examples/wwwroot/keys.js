// Subscribes to key presses and reports them to a .NET object.
export function listen(dotNet) {
    const handler = (event) => dotNet.invokeMethodAsync('OnKey', event.key);
    document.addEventListener('keydown', handler);
    return { dispose: () => document.removeEventListener('keydown', handler) };
}
