// Calls .NET once, when the element first intersects the viewport.
export function observe(element, dotNet) {
    const observer = new IntersectionObserver((entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
            observer.disconnect();
            dotNet.invokeMethodAsync('Visible');
        }
    });
    observer.observe(element);
    return observer;
}
