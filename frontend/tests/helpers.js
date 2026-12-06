// Shared helpers for the Jasmine specs
(function (window) {
  'use strict';

  var ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
  var NAME_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/name';

  function b64url(obj) {
    return window.btoa(JSON.stringify(obj)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
  }

  window.TestUtils = {
    API: 'http://localhost:5018/api',

    // Builds an unsigned JWT that looks like the ones the API issues
    makeToken: function (role, name, secondsFromNow) {
      var payload = {};
      payload[ROLE_CLAIM] = role;
      payload[NAME_CLAIM] = name || 'Test User';
      payload.exp = Math.floor(Date.now() / 1000) + (secondsFromNow === undefined ? 3600 : secondsFromNow);
      return b64url({ alg: 'HS256', typ: 'JWT' }) + '.' + b64url(payload) + '.signature';
    },

    loginAs: function (role, name) {
      window.sessionStorage.setItem('sm_token', window.TestUtils.makeToken(role, name));
    },

    clearSession: function () {
      window.sessionStorage.removeItem('sm_token');
    },

    // Synchronously loads a real view template served by Karma
    loadTemplate: function (name) {
      var xhr = new XMLHttpRequest();
      xhr.open('GET', '/base/views/' + name, false);
      xhr.send();
      return xhr.responseText;
    }
  };
})(window);
