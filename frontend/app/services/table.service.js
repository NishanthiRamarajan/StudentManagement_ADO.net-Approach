(function () {
  'use strict';

  // Search + sort + pagination + CSV export for every list page.
  angular.module('smApp').factory('TableService', ['$window', function ($window) {

    function text(value) {
      return (value === null || value === undefined) ? '' : String(value).toLowerCase();
    }

    function filter(items, query, fields) {
      var q = (query || '').trim().toLowerCase();
      if (!q) { return items.slice(); }

      return items.filter(function (item) {
        return fields.some(function (f) { return text(item[f]).indexOf(q) !== -1; });
      });
    }

    function sort(items, field, descending) {
      if (!field) { return items.slice(); }
      var dir = descending ? -1 : 1;

      return items.slice().sort(function (a, b) {
        var x = a[field], y = b[field];
        if (typeof x === 'number' && typeof y === 'number') { return (x - y) * dir; }
        return text(x).localeCompare(text(y), undefined, { numeric: true }) * dir;
      });
    }

    function paginate(items, page, size) {
      var pages = Math.max(1, Math.ceil(items.length / size));
      var current = Math.min(Math.max(1, page), pages);
      return {
        rows: items.slice((current - 1) * size, current * size),
        page: current,
        pages: pages,
        total: items.length
      };
    }

    function csvCell(value) {
      var s = (value === null || value === undefined) ? '' : String(value);
      return /[",\n\r]/.test(s) ? '"' + s.replace(/"/g, '""') + '"' : s;
    }

    function toCsv(items, columns) {
      var lines = [columns.map(function (c) { return csvCell(c.label); }).join(',')];
      items.forEach(function (item) {
        lines.push(columns.map(function (c) { return csvCell(item[c.key]); }).join(','));
      });
      return lines.join('\r\n');
    }

    function download(filename, content) {
      var blob = new $window.Blob([content], { type: 'text/csv;charset=utf-8;' });
      var url = $window.URL.createObjectURL(blob);
      var link = $window.document.createElement('a');
      link.href = url;
      link.download = filename;
      $window.document.body.appendChild(link);
      link.click();
      $window.document.body.removeChild(link);
      $window.URL.revokeObjectURL(url);
    }

    // A small stateful helper a controller keeps as vm.list
    function createList(options) {
      var list = {
        items: [],
        query: '',
        sortField: options.sortField || null,
        desc: false,
        page: 1,
        size: options.pageSize || 10,
        rows: [],
        pages: 1,
        total: 0,

        setItems: function (items) {
          list.items = items || [];
          list.refresh();
        },

        refresh: function () {
          var result = paginate(
            sort(filter(list.items, list.query, options.fields), list.sortField, list.desc),
            list.page,
            list.size
          );
          list.rows = result.rows;
          list.page = result.page;
          list.pages = result.pages;
          list.total = result.total;
        },

        search: function () { list.page = 1; list.refresh(); },

        sortBy: function (field) {
          if (list.sortField === field) { list.desc = !list.desc; }
          else { list.sortField = field; list.desc = false; }
          list.refresh();
        },

        arrow: function (field) {
          return list.sortField === field ? (list.desc ? ' \u25BE' : ' \u25B4') : '';
        },

        next: function () { list.page += 1; list.refresh(); },
        prev: function () { list.page -= 1; list.refresh(); },

        // Exports every row that matches the current search (not just the visible page)
        exportCsv: function (filename) {
          var matching = sort(filter(list.items, list.query, options.fields), list.sortField, list.desc);
          download(filename || 'export.csv', toCsv(matching, options.columns || []));
        }
      };

      return list;
    }

    return {
      filter: filter,
      sort: sort,
      paginate: paginate,
      toCsv: toCsv,
      download: download,
      createList: createList
    };
  }]);
})();
