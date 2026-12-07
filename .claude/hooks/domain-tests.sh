#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌려, 실패하면 종료 코드 2로 막는다.
# jq 없이 bash·git·grep·awk와 unity CLI만 쓴다.

GUIDE="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 1. 훅 입력을 읽고, 이미 이 훅 때문에 다시 도는 중이면 같은 실패로 계속 막지 않도록 끝낸다.
INPUT="$(cat)"
if printf '%s' "$INPUT" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2. 프로젝트 루트로 간다. unity에는 C:/... 꼴 경로를 넘긴다.
ROOT_DIR="${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}"
cd "$ROOT_DIR" || exit 0
PROJECT_PATH="$(pwd -W 2>/dev/null || pwd)"

# 3. 커밋하지 않은 변경(추적 안 된 파일 포함) 중 Assets/01_Script 아래 4.Domain 파일이 없으면 아무것도 하지 않는다.
if ! git status --porcelain --untracked-files=all -- Assets/01_Script 2>/dev/null | grep -q '/4\.Domain/'; then
    exit 0
fi

# 4. 열린 Editor에서 컴파일하고, 오류가 있으면 오류 메시지를 적고 막는다.
COMPILE_OUT="$(unity recompile --project-path "$PROJECT_PATH" --format json --no-banner 2>/dev/null)"
COMPILE_CODE=$?
if [ $COMPILE_CODE -ne 0 ] || printf '%s' "$COMPILE_OUT" | grep -Eq '"failed"[[:space:]]*:[[:space:]]*true'; then
    {
        echo "4.Domain 변경 뒤 컴파일에 실패했습니다. (unity recompile 종료 코드 $COMPILE_CODE)"
        MESSAGES="$(printf '%s\n' "$COMPILE_OUT" | grep -E '"message"' | sed -E 's/^[[:space:]]*"message"[[:space:]]*:[[:space:]]*//; s/,$//')"
        if [ -n "$MESSAGES" ]; then
            printf '%s\n' "$MESSAGES"
        else
            printf '%s\n' "$COMPILE_OUT"
        fi
        echo "$GUIDE"
    } >&2
    exit 2
fi

# 5. EditMode 테스트를 비동기로 시작한다. 동기 실행은 실패 메시지를 주지 않아 상태 조회로 결과를 받는다.
if ! unity command test run --mode editor --async-tests --project-path "$PROJECT_PATH" --result-only >/dev/null 2>&1; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트를 시작하지 못했습니다. Unity Editor가 열려 있는지 확인하세요."
        echo "$GUIDE"
    } >&2
    exit 2
fi

# 6. 테스트가 끝날 때까지 기다린다. (최대 600초)
STATUS_OUT=""
for _ in $(seq 1 300); do
    sleep 2
    STATUS_OUT="$(unity command test status --project-path "$PROJECT_PATH" --result-only 2>/dev/null)"
    if ! printf '%s' "$STATUS_OUT" | grep -Eq '"status"[[:space:]]*:[[:space:]]*"running"'; then
        break
    fi
done

# 7. 끝나지 않았거나 결과를 읽지 못했으면 막는다.
if ! printf '%s' "$STATUS_OUT" | grep -Eq '"status"[[:space:]]*:[[:space:]]*"completed"'; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트 결과를 받지 못했습니다."
        printf '%s\n' "$STATUS_OUT"
        echo "$GUIDE"
    } >&2
    exit 2
fi

# 8. 실패한 테스트의 이름과 메시지를 모은다.
FAILURES="$(printf '%s\n' "$STATUS_OUT" | awk '
    /"fullName"/ { name = $0; sub(/^[[:space:]]*"fullName"[[:space:]]*:[[:space:]]*"/, "", name); sub(/",?[[:space:]]*$/, "", name); failed = 0 }
    /"status"[[:space:]]*:[[:space:]]*"Failed"/ { failed = 1 }
    /"message"/ && failed { msg = $0; sub(/^[[:space:]]*"message"[[:space:]]*:[[:space:]]*/, "", msg); sub(/,[[:space:]]*$/, "", msg); print "- " name ": " msg; failed = 0 }
')"

# 9. 실패가 있으면 stderr에 적고 종료 코드 2로 막는다.
if [ -n "$FAILURES" ]; then
    {
        echo "4.Domain 변경 뒤 EditMode 테스트가 실패했습니다."
        printf '%s\n' "$FAILURES"
        echo "$GUIDE"
    } >&2
    exit 2
fi

exit 0
