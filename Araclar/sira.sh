# sira.sh komut... : testleri sırayla koşar, her birinin raporunu yazar
cd "E:/NEON_HORIZON_STUDIO/GAME_PROJECT/NeonHorizonİstanbul2077" || exit 1; R=Library/NHAuto/rapor.txt; C=Library/NHAuto/cmd.txt
L0=$(wc -l < Logs/Editor.log); printf refresh > $C; for i in $(seq 120); do [ -f $C ] || break; sleep .5; done; sleep 4; for i in $(seq 40); do tail -n +$L0 Logs/Editor.log | grep -aqE "Domain Reload Profiling|error CS" && break; sleep .5; done; sleep 2
for k in "$@"; do
  grep -aE 'during (Enter|Exit)PlayMode' Logs/Editor.log | tail -1 | grep -q Enter && { echo "OYUNDA, durdum"; exit; }
  r0=$(wc -l < $R); L0=$(wc -l < Logs/Editor.log); printf "$k" > $C; for i in $(seq 300); do sleep 1; tail -n +$((r0+1)) $R | grep -qE ' BITTI|HATA|ZAMAN ASIMI|(INSANLAR|ICAKTAR) HAZIR|KALABALIK|PROBE' && break; tail -n +$L0 Logs/Editor.log | grep -q 'error CS' && break; done
  echo "=== $k ($i sn)"; tail -n +$((r0+1)) $R | cut -c1-230; tail -n +$L0 Logs/Editor.log | grep -aE 'error CS|Exception' | sort | uniq -c | head -5 | cut -c1-220
  for i in $(seq 30); do sleep 1; grep -aE 'during (Enter|Exit)PlayMode' Logs/Editor.log | tail -1 | grep -q Exit && break; done; sleep 4
done; echo HEPSI BITTI
