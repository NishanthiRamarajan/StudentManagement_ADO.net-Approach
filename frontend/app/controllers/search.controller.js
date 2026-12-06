(function () {
  'use strict';

  angular.module('smApp').controller('SearchController',
    ['$location', 'PortalService', 'messageFrom', function ($location, PortalService, messageFrom) {
      var vm = this;

      vm.query = $location.search().q || '';
      vm.results = [];
      vm.groups = { Student: [], Teacher: [], Subject: [] };
      vm.searched = false;
      vm.loading = false;
      vm.error = null;
      vm.tooShort = false;

      vm.link = function (hit) {
        if (hit.type === 'Student') { return '#!/students/' + hit.id; }
        if (hit.type === 'Teacher') { return '#!/teachers/' + hit.id; }
        return '#!/subjects?q=' + encodeURIComponent(hit.title);
      };

      vm.run = function () {
        var q = (vm.query || '').trim();
        vm.error = null;
        vm.results = [];
        vm.groups = { Student: [], Teacher: [], Subject: [] };
        vm.tooShort = q.length > 0 && q.length < 2;
        vm.searched = false;

        if (q.length < 2) { return; }

        vm.loading = true;
        return PortalService.search(q).then(function (hits) {
          vm.results = hits;
          hits.forEach(function (h) { if (vm.groups[h.type]) { vm.groups[h.type].push(h); } });
          vm.searched = true;
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Search failed.');
        }).finally(function () {
          vm.loading = false;
        });
      };

      // Putting the term in the URL re-runs the page, so results can be bookmarked
      vm.submit = function () {
        $location.search('q', (vm.query || '').trim());
      };

      vm.run();
    }]);
})();
