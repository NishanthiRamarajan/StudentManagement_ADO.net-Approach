// Copies the third-party files the browser needs into ./vendor so index.html never depends on a CDN.
// Runs automatically after `npm install`.
const fs = require('fs');
const path = require('path');

const root = path.join(__dirname, '..');
const files = [
  ['node_modules/angular/angular.min.js', 'vendor/angular.min.js'],
  ['node_modules/angular-route/angular-route.min.js', 'vendor/angular-route.min.js'],
  ['node_modules/bootstrap/dist/css/bootstrap.min.css', 'vendor/bootstrap.min.css']
];

fs.mkdirSync(path.join(root, 'vendor'), { recursive: true });

files.forEach(function (pair) {
  const from = path.join(root, pair[0]);
  const to = path.join(root, pair[1]);
  if (!fs.existsSync(from)) {
    console.warn('vendor: missing ' + pair[0] + ' (run npm install first)');
    return;
  }
  fs.copyFileSync(from, to);
  console.log('vendor: ' + pair[1]);
});
