// Karma runs the Jasmine specs in a real (headless) Chrome browser.
module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-route/angular-route.js',
      'node_modules/angular-mocks/angular-mocks.js',
      'app/app.js',
      'app/services/*.js',
      'app/controllers/*.js',
      'tests/helpers.js',
      'tests/**/*.spec.js',
      // real view templates are served (not executed) so specs can compile them
      { pattern: 'views/*.html', included: false, served: true }
    ],
    browsers: ['ChromeHeadlessNoSandbox'],
    customLaunchers: {
      ChromeHeadlessNoSandbox: { base: 'ChromeHeadless', flags: ['--no-sandbox'] }
    },
    reporters: ['progress'],
    singleRun: true
  });
};
