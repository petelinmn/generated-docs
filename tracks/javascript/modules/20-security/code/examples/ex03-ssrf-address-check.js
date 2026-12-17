/**
 * Example: blocking private and special addresses with net.BlockList (an SSRF guard).
 *
 * Module: javascript/20-security (expert)
 * Run: node examples/ex03-ssrf-address-check.js
 */

import { BlockList, isIP } from 'node:net';

const internal = new BlockList();
for (const [net, bits] of [['10.0.0.0', 8], ['127.0.0.0', 8], ['169.254.0.0', 16], ['172.16.0.0', 12], ['192.168.0.0', 16]]) {
  internal.addSubnet(net, bits, 'ipv4');
}
const isPublicAddress = (ip) => !internal.check(ip, isIP(ip) === 6 ? 'ipv6' : 'ipv4');

for (const ip of ['127.0.0.1', '169.254.169.254', '172.20.0.1', '172.32.0.1', '8.8.8.8', '::ffff:10.0.0.1']) {
  console.log(ip.padEnd(18), isPublicAddress(ip) ? 'public' : 'blocked');
}
// the check must run on the address the connection really uses, not on the host name that was validated earlier
