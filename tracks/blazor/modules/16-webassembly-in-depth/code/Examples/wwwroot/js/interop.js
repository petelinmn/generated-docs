export function getUserAgent() {
    return navigator.userAgent;
}

export async function callDotNet(a, b) {
    const { getAssemblyExports } = await globalThis.getDotnetRuntime(0);
    const exports = await getAssemblyExports("Examples.dll");
    return exports.Examples.Interop.Add(a, b);
}
