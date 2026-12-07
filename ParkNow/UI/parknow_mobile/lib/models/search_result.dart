/// Paged list returned by every list endpoint (`PageResult<T>` on the API).
class SearchResult<T> {
  final List<T> items;
  final int? totalCount;

  const SearchResult({required this.items, this.totalCount});
}
