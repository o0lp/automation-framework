// Runs the Python and TypeScript examples of the guides with the released packages: node eng/guide-examples.mjs [python] [typescript]
// It takes every block that starts with the name of its file, such as "# tests/test_cart.py". They call the practice site, so they need the network.
import { mkdtempSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';

const root = join(import.meta.dirname, '..');
const guides = [join(root, 'website', 'index.md'), ...readdirSync(join(root, 'docs')).filter((file) => file.endsWith('.md')).map((file) => join(root, 'docs', file))];
const languages = {
  python: { comment: '#', files: {}, run: [['python3', '-m', 'venv', '.venv'], ['.venv/bin/pip', 'install', '--quiet', 'softly-automation'], ['.venv/bin/pytest', '-q']] },
  typescript: {
    comment: '//',
    files: {
      'package.json': '{ "private": true, "type": "module" }',
      'tsconfig.json': '{ "compilerOptions": { "module": "nodenext", "target": "es2023", "strict": true, "noEmit": true, "skipLibCheck": true, "types": ["node"] } }',
    },
    run: [
      ['npm', 'install', '--silent', '--save-dev', '@o0lp/softly-automation', 'vitest', 'typescript', '@types/node'],
      ['npx', 'tsc'], ['npx', 'vitest', 'run'],
    ],
  },
};

for (const name of process.argv.length > 2 ? process.argv.slice(2) : Object.keys(languages)) {
  const { comment, files, run } = languages[name];
  const folder = mkdtempSync(join(tmpdir(), `guide-${name}-`));
  const examples = { ...files };
  for (const guide of guides) {
    for (const [, file, code] of readFileSync(guide, 'utf8').matchAll(new RegExp(`\`\`\`${name}\\n${comment} (\\S+\\.\\w+)\\n(.*?)\`\`\``, 'gs'))) {
      if (examples[file]) throw new Error(`Two examples are called ${file}.`);
      examples[file] = code;
    }
  }
  for (const [file, text] of Object.entries(examples)) {
    mkdirSync(dirname(join(folder, file)), { recursive: true });
    writeFileSync(join(folder, file), text);
  }
  console.log(`${name}: ${Object.keys(examples).join(', ')} in ${folder}`);
  for (const [program, ...args] of run) execFileSync(program, args, { cwd: folder, stdio: 'inherit' });
}
