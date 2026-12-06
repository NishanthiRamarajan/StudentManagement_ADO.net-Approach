(function () {
  'use strict';

  angular.module('smApp').controller('HomeController',
    ['AuthService', 'PortalService', 'messageFrom', function (AuthService, PortalService, messageFrom) {
      var vm = this;

      vm.loggedIn = AuthService.isLoggedIn();
      vm.user = AuthService.user();
      vm.canModify = AuthService.canModify;
      vm.overview = null;
      vm.loading = false;
      vm.error = null;

      vm.notices = [
        { tag: 'Exam',    text: 'Mid-semester examinations begin on 10 December. Check the Examinations page for your schedule.' },
        { tag: 'Notice',  text: 'Attendance below 75% may restrict eligibility for end-semester examinations.' },
        { tag: 'Event',   text: 'Annual Tech Fest registrations are open for all departments.' },
        { tag: 'Library', text: 'Library hours extended to 9 PM during the examination period.' }
      ];

      // width (in %) of a bar relative to the largest value in a list
      vm.relative = function (value, list) {
        var max = 0;
        (list || []).forEach(function (item) { if (item.value > max) { max = item.value; } });
        return max ? Math.round(value * 100 / max) : 0;
      };

      vm.donut = function (percent) {
        var p = Math.max(0, Math.min(100, percent || 0));
        return { background: 'conic-gradient(#159B75 0 ' + p + '%, #e4f4ec 0)' };
      };

      vm.load = function () {
        if (!vm.loggedIn) { return; }

        vm.loading = true;
        vm.error = null;

        return PortalService.overview().then(function (data) {
          vm.overview = data;
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Could not load the overview.');
        }).finally(function () {
          vm.loading = false;
        });
      };

      vm.load();
    }]);
})();
