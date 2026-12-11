# Cấu trúc theo feature (package by feature)

Mỗi feature là một "package" độc lập trong `features/`.

## Quy ước

- `app/`: chỉ dùng cho routing, layout, metadata, composition. Không đặt business logic lớn ở đây.
- `features/<ten-feature>/`: chứa toàn bộ code nghiệp vụ của feature đó.
- `core/`: phần dùng chung cấp dự án (hạ tầng/lõi). Feature nào cần thì import.

## Cấu trúc gợi ý cho một feature

```text
features/<ten-feature>/
├── components/   # UI của feature
├── hooks/        # hook/state của feature
├── services/     # gọi API / business logic của feature
├── types/        # type/interface của feature
├── utils/        # helper riêng của feature
└── index.ts      # điểm export công khai (tùy chọn)
```

## Nguyên tắc

- Ưu tiên đặt code gần nơi sử dụng (theo feature), không chia theo kiểu kỹ thuật toàn project.
- `core/` dùng cho phần chung cấp dự án; không nhét logic nghiệp vụ riêng của feature vào `core/`.
- Khi một phần chỉ thuộc một feature, giữ nó trong feature đó.
