(function () {
  'use strict';

  // Shared list + search + sort + pagination + add/edit/delete behaviour for a resource page.
  // Role rules come from cfg.canModify(): Student never gets a true here, so all write
  // actions silently do nothing for them (the API would answer 403 anyway).
  angular.module('smApp').factory('CrudFactory', ['TableService', 'messageFrom', function (TableService, messageFrom) {

    function attach(vm, cfg) {
      vm[cfg.listKey] = [];
      vm.list = TableService.createList({ fields: cfg.fields, columns: cfg.columns, sortField: cfg.sortField });
      vm.list.query = cfg.initialQuery || '';

      vm.loading = false;
      vm.error = null;
      vm.success = null;
      vm.form = null;          // null = form hidden
      vm.editingId = null;     // null = creating

      vm.canModify = function () { return !!cfg.canModify(); };

      vm.load = function () {
        vm.loading = true;
        vm.error = null;

        var request = cfg.fetch ? cfg.fetch() : cfg.service.getAll();

        return request.then(function (data) {
          vm[cfg.listKey] = data;
          vm.list.setItems(data);
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Failed to load ' + cfg.plural + '.');
        }).finally(function () {
          vm.loading = false;
        });
      };

      vm.startAdd = function () {
        if (!vm.canModify()) { return; }
        vm.editingId = null;
        vm.form = cfg.blank();
      };

      vm.startEdit = function (item) {
        if (!vm.canModify() || !cfg.toForm) { return; }
        vm.editingId = item[cfg.idField];
        vm.form = cfg.toForm(item);
      };

      vm.cancel = function () { vm.form = null; vm.editingId = null; };

      vm.save = function () {
        if (!vm.canModify()) { return; }
        vm.error = null;
        vm.success = null;

        var request = vm.editingId
          ? cfg.service.update(vm.editingId, vm.form)
          : cfg.service.create(vm.form);

        return request.then(function (data) {
          vm.success = (data && data.message) || 'Saved.';
          vm.cancel();
          return vm.load();
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Failed to save ' + cfg.singular + '.');
        });
      };

      vm.remove = function (item) {
        if (!vm.canModify()) { return; }
        vm.error = null;
        vm.success = null;

        return cfg.service.remove(item[cfg.idField]).then(function (data) {
          vm.success = (data && data.message) || 'Deleted.';
          return vm.load();
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Failed to delete ' + cfg.singular + '.');
        });
      };

      vm.exportCsv = function () { vm.list.exportCsv(cfg.csvName); };
    }

    return { attach: attach };
  }]);
})();
