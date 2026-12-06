describe('TableService (search, sort, pagination, CSV)', function () {
  var TableService;

  beforeEach(module('smApp', function ($provide) { $provide.value('$route', {}); }));
  beforeEach(inject(function (_TableService_) { TableService = _TableService_; }));

  var PEOPLE = [
    { id: 1, name: 'Asha Kumar', department: 'CSE', year: 2 },
    { id: 2, name: 'ravi shankar', department: 'ECE', year: 3 },
    { id: 3, name: 'Divya Menon', department: 'CSE', year: 10 },
    { id: 4, name: 'Arjun Nair', department: 'Maths', year: 1 }
  ];

  describe('filter', function () {
    it('matches case-insensitively on any of the given fields', function () {
      expect(TableService.filter(PEOPLE, 'RAVI', ['name']).map(function (p) { return p.id; })).toEqual([2]);
      expect(TableService.filter(PEOPLE, 'cse', ['department']).length).toBe(2);
    });

    it('matches numbers too', function () {
      expect(TableService.filter(PEOPLE, '10', ['year']).length).toBe(1);
    });

    it('an empty or blank query returns everything (as a copy)', function () {
      var all = TableService.filter(PEOPLE, '   ', ['name']);
      expect(all.length).toBe(4);
      expect(all).not.toBe(PEOPLE);
    });

    it('returns nothing when no field matches', function () {
      expect(TableService.filter(PEOPLE, 'zzz', ['name', 'department'])).toEqual([]);
    });

    it('ignores null / missing values without throwing', function () {
      expect(TableService.filter([{ name: null }, {}], 'x', ['name'])).toEqual([]);
    });
  });

  describe('sort', function () {
    it('sorts text ascending and descending, ignoring case', function () {
      expect(TableService.sort(PEOPLE, 'name', false).map(function (p) { return p.id; })).toEqual([4, 1, 3, 2]);
      expect(TableService.sort(PEOPLE, 'name', true).map(function (p) { return p.id; })).toEqual([2, 3, 1, 4]);
    });

    it('sorts numbers numerically (10 comes after 3)', function () {
      expect(TableService.sort(PEOPLE, 'year', false).map(function (p) { return p.year; })).toEqual([1, 2, 3, 10]);
    });

    it('does not modify the original array', function () {
      var before = PEOPLE.map(function (p) { return p.id; });
      TableService.sort(PEOPLE, 'name', true);
      expect(PEOPLE.map(function (p) { return p.id; })).toEqual(before);
    });
  });

  describe('paginate', function () {
    var items = [1, 2, 3, 4, 5, 6, 7];

    it('returns the requested page and totals', function () {
      var r = TableService.paginate(items, 2, 3);
      expect(r.rows).toEqual([4, 5, 6]);
      expect(r.pages).toBe(3);
      expect(r.total).toBe(7);
    });

    it('clamps an out-of-range page', function () {
      expect(TableService.paginate(items, 99, 3).page).toBe(3);
      expect(TableService.paginate(items, 0, 3).page).toBe(1);
    });

    it('always has at least one page, even when empty', function () {
      var r = TableService.paginate([], 1, 10);
      expect(r.pages).toBe(1);
      expect(r.rows).toEqual([]);
    });
  });

  describe('toCsv', function () {
    it('writes a header and quotes cells that contain commas, quotes or newlines', function () {
      var csv = TableService.toCsv(
        [{ name: 'Kumar, Asha', note: 'says "hi"' }, { name: 'Ravi', note: null }],
        [{ key: 'name', label: 'Name' }, { key: 'note', label: 'Note' }]);

      expect(csv.split('\r\n')).toEqual([
        'Name,Note',
        '"Kumar, Asha","says ""hi"""',
        'Ravi,'
      ]);
    });
  });

  describe('createList', function () {
    function make(pageSize) {
      var list = TableService.createList({ fields: ['name', 'department'], pageSize: pageSize || 2 });
      list.setItems(PEOPLE);
      return list;
    }

    it('shows the first page and counts the matches', function () {
      var list = make();
      expect(list.rows.length).toBe(2);
      expect(list.total).toBe(4);
      expect(list.pages).toBe(2);
    });

    it('search() filters and goes back to page 1', function () {
      var list = make();
      list.next();
      expect(list.page).toBe(2);

      list.query = 'cse';
      list.search();

      expect(list.page).toBe(1);
      expect(list.total).toBe(2);
    });

    it('sortBy() toggles direction on the same column', function () {
      var list = make(10);
      list.sortBy('name');
      expect(list.rows[0].name).toBe('Arjun Nair');
      expect(list.arrow('name')).toContain('\u25B4');

      list.sortBy('name');
      expect(list.rows[0].name).toBe('ravi shankar');
      expect(list.arrow('name')).toContain('\u25BE');
    });

    it('next() and prev() move between pages', function () {
      var list = make();
      list.next();
      expect(list.page).toBe(2);
      list.prev();
      expect(list.page).toBe(1);
    });
  });
});
