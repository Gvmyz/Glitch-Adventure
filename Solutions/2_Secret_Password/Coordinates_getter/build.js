const esbuild = require("esbuild");

esbuild.build({
    entryPoints: ["Secret_Password_exploit.ts"], // Your Frida script
    outfile: "output.js", // The compiled output file
    bundle: true, // Bundle all dependencies
    platform: "node", // Ensures compatibility with Frida runtime
    format: "cjs", // Use CommonJS for Frida compatibility
    target: "es6", // Use ES6 for compatibility
    external: ["frida"], // Exclude Frida's built-in modules
}).catch(() => process.exit(1));