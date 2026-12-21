// PreToolUse 훅: C# 코드를 grep으로 검색하려 하면 막고 Serena 도구를 쓰도록 안내한다.
// - Grep 도구: type이 cs, glob이 .cs, path가 .cs 파일이거나 Assets/02_Scripts 안이면 막는다.
//   대상 지정 없이 폴더·저장소 전체를 검색하면 막지 않고 알림만 덧붙인다(프리팹·YAML 검색은 grep이 맞으므로).
// - Bash/PowerShell: grep·rg·findstr·Select-String이 실행되는 파이프라인에 .cs가 들어 있으면 막는다.
let raw = '';
process.stdin.on('data', (c) => (raw += c));
process.stdin.on('end', () => {
  let input;
  try {
    input = JSON.parse(raw);
  } catch {
    return; // 입력을 못 읽으면 아무것도 하지 않는다
  }
  const tool = input.tool_name || '';
  const ti = input.tool_input || {};

  const csExt = /\.cs\b|[{,]cs[,}]/i;
  const scriptsDir = /(^|[\\/])Assets[\\/]02_Scripts([\\/]|$)/i;
  const guide =
    'C# 코드는 grep 대신 Serena를 쓴다: 심볼 이름으로 찾기는 mcp__serena__find_symbol, ' +
    '파일 구조는 get_symbols_overview, 참조는 find_referencing_symbols, ' +
    '문자열·패턴 검색은 search_for_pattern(paths_include_glob로 범위 지정).';

  let deny = false;
  let remind = false;

  if (tool === 'Grep') {
    const type = String(ti.type || '').toLowerCase();
    const glob = String(ti.glob || '');
    const p = String(ti.path || '');
    if (type === 'cs' || type === 'csharp' || csExt.test(glob) || /\.cs$/i.test(p) || scriptsDir.test(p)) {
      deny = true;
    } else if (!type && !glob && !/\.[a-z0-9]+$/i.test(p)) {
      // 특정 파일(확장자 있음)을 콕 집은 검색은 알림도 생략
      remind = true;
    }
  } else if (tool === 'Bash' || tool === 'PowerShell') {
    // 명령 텍스트 전체가 아니라, 실제로 grep류가 실행되는 파이프라인만 본다.
    // (커밋 메시지·heredoc 본문에 "grep"과 ".cs"라는 글자가 들어 있어도 막지 않게)
    const cmd = String(ti.command || '');
    const grepTool = /^(?:sudo\s+)?(?:git\s+grep|grep|egrep|fgrep|rg|findstr|Select-String|sls)\b/i;
    for (const pipeline of cmd.split(/\r?\n|;|&&|\|\||\$\(|`/)) {
      const segs = pipeline.split('|').map((s) => s.trim().replace(/^[({\s]+/, ''));
      if (segs.some((s) => grepTool.test(s)) && csExt.test(pipeline)) {
        deny = true;
        break;
      }
    }
  }

  if (deny) {
    process.stdout.write(
      JSON.stringify({
        hookSpecificOutput: {
          hookEventName: 'PreToolUse',
          permissionDecision: 'deny',
          permissionDecisionReason: guide,
        },
      })
    );
  } else if (remind) {
    process.stdout.write(
      JSON.stringify({
        hookSpecificOutput: {
          hookEventName: 'PreToolUse',
          additionalContext: '대상 없이 전체를 grep 했다. 찾는 것이 C# 코드라면 ' + guide,
        },
      })
    );
  }
});
