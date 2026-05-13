void main() {
  var list = [1, 2, 3, 4, 5];
  print('Initial List: $list');

  list.add(6);
  print('After Adding 6: $list');

  var emptyList = [];
  List<int> typedList = [1, 2, 3];
  var fixedList = List<int>.filled(3, 0);

  list.remove(3);
  print('After Removing 3: $list');

  list.removeAt(0);
  print('After Removing Index 0: $list');

  print('First Element: ${list.first}');
  print('Last Element: ${list.last}');
  print('Length: ${list.length}');
  print('Is Empty: ${list.isEmpty}');
  print('Is Not Empty: ${list.isNotEmpty}');

  print('Contains 5: ${list.contains(5)}');
  print('Index of 4: ${list.indexOf(4)}');
  print('Sublist (1, 3): ${list.sublist(1, 3)}');
  print('Reversed: ${list.reversed.toList()}');
  print('Joined: ${list.join(' - ')}');

  var doubled = list.map((x) => x * 2).toList();
  print('Mapped (x2): $doubled');

  var filtered = list.where((x) => x > 2).toList();
  print('Filtered (>2): $filtered');

  var sum = list.reduce((a, b) => a + b);
  print('Sum (Reduce): $sum');

  list.sort((a, b) => b.compareTo(a));
  print('Sorted Descending: $list');

  var list2 = [0, ...list, 7];
  print('Spread Operator: $list2');

  var list3 = [1, 2, if (true) 3, 4];
  print('Conditional List: $list3');

  print('Looping through elements:');
  for (var item in list) {
    print(item);
  }

  list.clear();
  print('After Clearing: $list');
}