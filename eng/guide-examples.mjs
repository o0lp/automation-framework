// Runs the Python, TypeScript and Java examples of the guides with the released packages: node eng/guide-examples.mjs [python] [typescript] [java]
// It takes every block that starts with the name of its file, such as "# tests/test_cart.py". They call the practice site, so they need the network.
import { mkdtempSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';

const root = join(import.meta.dirname, '..');
const guides = [join(root, 'website', 'index.md'), ...readdirSync(join(root, 'docs')).filter((file) => file.endsWith('.md')).map((file) => join(root, 'docs', file))];
// The version that the guides tell people to install. Maven takes a package that was built on this computer first.
const javaVersion = readFileSync(join(root, 'docs', 'getting-started.md'), 'utf8').match(/<artifactId>softly-automation<\/artifactId>\s*<version>(.+?)</)[1];
const dependency = (group, name, version) => `<dependency><groupId>${group}</groupId><artifactId>${name}</artifactId>${version ? `<version>${version}</version>` : ''}<scope>test</scope></dependency>`;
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
  java: {
    comment: '//',
    files: {
      'pom.xml': `<project xmlns="http://maven.apache.org/POM/4.0.0"><modelVersion>4.0.0</modelVersion><groupId>shop</groupId><artifactId>shop</artifactId><version>1</version>
<properties><maven.compiler.release>17</maven.compiler.release><project.build.sourceEncoding>UTF-8</project.build.sourceEncoding></properties>
<dependencyManagement><dependencies><dependency><groupId>org.junit</groupId><artifactId>junit-bom</artifactId><version>6.1.3</version><type>pom</type><scope>import</scope></dependency></dependencies></dependencyManagement>
<dependencies>${dependency('com.o0lp', 'softly-automation', javaVersion)}${dependency('org.junit.jupiter', 'junit-jupiter')}${dependency('org.junit.platform', 'junit-platform-launcher')}</dependencies></project>`,
      'src/test/resources/junit-platform.properties': 'junit.jupiter.extensions.autodetection.enabled=true',
    },
    run: [['mvn', '-B', '-ntp', 'test']],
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
