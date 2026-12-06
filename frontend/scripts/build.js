// Builds ./dist (the folder published to GitHub Pages).
// Set API_BASE_URL (for example https://my-api.azurewebsites.net/api) to point the site at your API.
const fs = require('fs');
const path = require('path');

const root = path.join(__dirname, '..');
const dist = path.join(root, 'dist');

function copy(rel) {
  const from = path.join(root, rel);
  const to = path.join(dist, rel);
  fs.cpSync(from, to, { recursive: true });
}

fs.rmSync(dist, { recursive: true, force: true });
fs.mkdirSync(dist, { recursive: true });

['index.html', 'app', 'views', 'assets', 'vendor'].forEach(copy);

const api = process.env.API_BASE_URL || 'http://localhost:5018/api';
fs.writeFileSync(
  path.join(dist, 'config.js'),
  'window.APP_CONFIG = { API_BASE: ' + JSON.stringify(api) + ' };\n'
);

// GitHub Pages: do not run Jekyll
fs.writeFileSync(path.join(dist, '.nojekyll'), '');

console.log('Built dist/ with API_BASE = ' + api);
