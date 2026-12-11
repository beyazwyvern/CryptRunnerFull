"""Builds the SEN4013 project report PDF.  Usage: python build_report.py  (reads data/results.csv, writes out/...pdf)"""
import csv, json, os, sys
from xml.sax.saxutils import escape as esc
from collections import OrderedDict, Counter
from pdfcommon import *
from reportlab.platypus import NextPageTemplate

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, 'out', 'SEN4013_Part3_Project_Report.pdf')
os.makedirs(os.path.dirname(OUT), exist_ok=True)
TC = json.load(open(os.path.join(HERE, 'data', 'testcases.json')))
AN = json.load(open(os.path.join(HERE, 'data', 'analysis.json')))
IMG = lambda n: os.path.join(HERE, 'data', 'img', n)


from collections import Counter as _C
PRIN_ORDER = ['Sensitivity','Redundancy','Restriction','Partition','Visibility','Feedback']
DEP_ORDER = ['Correctness','Reliability','Robustness','Safety']
def _ids(pred, k=8):
    ids = [t['id'] for t in TC if pred(t)]
    return len(ids), (', '.join(ids[:k]) + (', ... (+%d)' % (len(ids) - k) if len(ids) > k else ''))

# ---------- results
R = {}
with open(os.path.join(HERE, 'data', 'results.csv'), newline='') as f:
    for row in csv.DictReader(f):
        R[row['id'].strip()] = (row['status'].strip(), row['notes'].strip())
def rs(i): return R.get(i, ('', ''))[0]
def rn(i): return R.get(i, ('', ''))[1]
def stat(i):
    s = rs(i).upper()
    if s in ('PASS', 'P'): return '<font color="#1b7f3b"><b>PASS</b></font>'
    if s in ('FAIL', 'F'): return '<font color="#b00020"><b>FAIL</b></font>'
    return '<font color="#999999">not run</font>'
n_run = sum(1 for t in TC if rs(t['id']).upper() in ('PASS', 'P', 'FAIL', 'F'))
n_pass = sum(1 for t in TC if rs(t['id']).upper() in ('PASS', 'P'))
n_fail = sum(1 for t in TC if rs(t['id']).upper() in ('FAIL', 'F'))
DRAFT = n_run < len(TC)
ENV_UNITY = rs('ENV:unity') or 'Unity 6000.0.23f1 (to be confirmed when the tests are run)'
ENV_DATE = rs('ENV:date') or 'date to be filled in'
def val(i, dash='n/a'): return rs(i) or dash

doc = Doc(OUT, 'SEN4013 Project Report - Verification and Validation of CryptRunner (Unity 2D Roguelike)',
          'SEN4013 Software Verification and Validation | Project Report | A. B. Aydin (1802627)')
W = doc.width
st = []
# ---------- cover
st += [Spacer(1, 3.2*cm),
 Paragraph('SEN4013 SOFTWARE VERIFICATION AND VALIDATION', S('c0', fontName='DV-B', fontSize=11, textColor=BLUE, alignment=TA_CENTER)),
 Paragraph('Project Report (Part 3)', S('c1', fontName='DV-B', fontSize=13, textColor=GREY, alignment=TA_CENTER, spaceBefore=6)),
 Paragraph('Verification and Validation of <i>CryptRunner</i>, a Student-Developed Indie 2D Roguelike Game in Unity',
           S('c2', fontName='DV-B', fontSize=21, leading=27, textColor=NAVY, alignment=TA_CENTER, spaceBefore=14)),
 Spacer(1, 1*cm),
 Paragraph('Project topic: Indie 2D Roguelike Game (Student Developed)', S('c3', fontName='DV-I', fontSize=10.5, alignment=TA_CENTER, textColor=GREY)),
 Spacer(1, 2.6*cm),
 tbl([['Group member','Atilla Bora AYDIN'],['Student ID','1802627'],['Group size','1 (individual group)'],
      ['Course','SEN4013 Software Verification and Validation'],['Platform','Unity 2D, C#, Unity Test Framework (NUnit)'],
      ['Submission','December 2026']], [4*cm, 8.5*cm], header=False, zebra=False, extra=[('BACKGROUND',(0,0),(0,-1),LIGHT)]),
 Spacer(1, 1.2*cm)]
if DRAFT:
    st += [Paragraph('<b>DRAFT - NOT FINAL.</b> %d of %d test cases have a recorded result. Fill in data/results.csv after running the tests in Unity and rebuild this report. '
                     'Sections marked "not run" / "n/a" contain no results yet.' % (n_run, len(TC)), note)]
# ---------- AI declaration (front matter)
h1x = ParagraphStyle('h1x', parent=h1)
decl = [Paragraph('STUDENT AI DECLARATION', h1x),
 P('<i>Prepared according to the AI Use Policy of the SEN4013 project assignment (Limited and Conditional Use). If the course syllabus provides an official form, copy these entries into that form.</i>', bodyL),
 tbl([['Student name','Atilla Bora AYDIN'],['Student ID','1802627'],['Course / assignment','SEN4013 Software Verification and Validation - Project (Parts 1-4)'],
      ['Group','Individual'],['Date', ENV_DATE if rs('ENV:date') else '____ December 2026']], [4.5*cm, W-4.5*cm], header=False, zebra=False, extra=[('BACKGROUND',(0,0),(0,-1),LIGHT)]),
 Spacer(1, 6),
 P('<b>1. AI tool(s) used</b>'),
 tbl([['Tool','Version / access','Purpose of use'],
      ['Claude (Anthropic)','Claude Sonnet 5.5, web chat (claude.ai)',
       '(a) Summarising the assignment documents and course lecture slides; (b) brainstorming the game concept and test ideas; (c) drafting the Unity C# rule code and the NUnit test code; (d) drafting the structure and wording of the Part 1 tools review, '
       'this project report and the presentation outline; (e) generating the diagrams and the PDF files.']],
     [3.6*cm, 4.4*cm, W-8.0*cm]),
 Spacer(1, 6),
 P('<b>2. How the AI output was handled</b>'),
 *BL(['I reviewed the AI-generated code and tests, ran them in Unity, and checked that the expected results follow from the requirements.',
      'I am responsible for the verification and validation approach, the test case design and the analysis of the results, and I understand and can explain them.',
      'Results reported in this document come from my own test runs in Unity; they were not generated by AI.',
      'I am responsible for the correctness, originality and academic integrity of everything I submit.']),
 Spacer(1, 6),
 P('<b>3. Declaration</b>'),
 P('I declare that the information above is complete and true.'),
 Spacer(1, 14),
 tbl([['Signature: ______________________', 'Date: ______________________']], [W/2, W/2], header=False, zebra=False), Spacer(1, 10)]


st += [NextPageTemplate('main'), PageBreak()] + decl
toc = TableOfContents(); toc.levelStyles = [S('t0', fontName='DV-B', fontSize=9.5, leftIndent=0, spaceBefore=4, leading=13), S('t1', fontSize=8.8, leftIndent=14, leading=12)]
st += [Paragraph('Contents', h1x), toc]

# ---------- 1 Introduction
st += [H1('1. INTRODUCTION'), H2('1.1 Purpose'),
 P('This report is about the testing I did for <b>CryptRunner</b>, a small 2D roguelike game that I made in Unity for my project topic ("Indie 2D Roguelike Game"). The game has movement, health, combat, loot and a simple enemy AI. '
   'Each of these has clear inputs, outputs and if-conditions, so I can test them one by one.'),
 P('My goals were: (i) to use what we learned in the course on a real program, (ii) to write test cases with different methods, (iii) to report the results and the problems I found honestly, and (iv) to write down what I would improve next.'),
 P('<b>Terms.</b> A <b>fault</b> is wrong code, a <b>failure</b> is wrong behaviour you can see. <b>Verification</b> checks that the code matches the rules I wrote down; <b>validation</b> checks that the game works for a player.'),
 P('<b>How the report is organised.</b> It follows the sample table of contents from the assignment. The AI declaration is at the front. Section 2 is validation (what the game should do and how I checked it with players), Section 3 is verification (reasoning and the testing approach), '
   'Section 4 has the test results, Section 5 the problems I found, and Section 6 my recommendations. The appendices show which test covers which branch and how to repeat my work.')]

# ---------- 2 Validation
st += [H1('2. VALIDATION'), H2('2.1 Objectives and Scope of the Software'),
 P('<b>What the game is.</b> CryptRunner is a single-screen arena game. You move a green square, fight a few red enemies in real time, pick up random loot (coins and health potions) and try to kill all enemies before you die. Enemies chase you and hurt you when their body touches yours. '
   'Every run is different (random positions, loot and critical hits). When you die the run is over, and you press R to start a new one.'),
 P('<b>What I wanted from V&amp;V.</b> (O1) Check that the rules are implemented as I specified them. (O2) Check that the rule code survives wrong or extreme inputs. (O3) Get numbers that show the tests are good enough (coverage, transition coverage, seeded faults). '
   '(O4) Check that a first-time player understands and can play the game.'),
 H3('Game features and their rules (specification used as the verification baseline)'),
 tbl([['Feature','Rules (what must hold)','Verified by'],
  ['<b>Player Movement</b>','Player moves with WASD/arrow keys at 5 units/s (keyboard input: each axis is -1, 0 or 1); diagonal movement is normalised so it is not faster; position is clamped to the arena bounds. Speed must not be negative.','M01-M15, V01'],
  ['<b>Health System</b>','Player has 100 HP, enemies 30 HP. HP never becomes negative or exceeds the maximum; damage to a dead entity is ignored; healing a dead entity is ignored; the death event fires exactly once.','H01-H15'],
  ['<b>Combat and Cooldown</b>','Damage = base damage (10, the same for the player\'s attack and for an enemy touch); a critical hit (15% chance, player only) doubles it; zero base damage deals nothing. The range check is inclusive. The player\'s attack is a sword swing: it reaches 1.5 units and only hits enemies in the half circle (180 degrees) in front of the player, in the direction the player last walked; the edge of the half circle counts as inside. The swing is rate-limited by a cooldown (0.4 s); an enemy hurts the player when its body is within 0.8 units, at most once per second (the same cooldown class).','C01-C14, K01-K08, G05'],
  ['<b>Loot Drops</b>','A defeated enemy drops: nothing (50%), coin (30%), health potion (20%). The roll is a number in [0,1); values outside the range are rejected.','L01-L09'],
  ['<b>Inventory and Potions</b>','Coins are only a score. At most 3 potions; a potion heals 25 HP and is consumed only if it can help (player alive and not at full HP).','I01-I10'],
  ['<b>Enemy AI</b>','Enemy states Idle, Chase, Dead. Idle->Chase when the player is within the detection range (6); Chase->Idle only beyond 1.5x detection range (hysteresis); Dead is terminal and reached when the enemy dies. The enemy has no attack state: its touch damage is part of Combat.','E01-E15, G03'],
  ['<b>Run Loop</b> (roguelike cycle)','Random layout and loot each run; permadeath; win when all enemies are dead; restart with R.','Play-test AT-07, AT-08 (restart logic is Unity code, see UL-01)'],
  ['<b>On-screen Feedback</b>','HUD shows HP, coins, potions, enemies left, event messages and win/lose text; enemy colour shows its AI state.','Play-test AT-01 to AT-09']],
  [2.6*cm, W-5.6*cm, 3.0*cm]),
 Spacer(1, 4),
 H3('Base values'),
 P('The game is built on five base values. They are public fields of the Player and Enemy scripts, so they are visible and adjustable in the Unity Inspector, and the tests use the same numbers. Every value has a use in the tests:'),
 tbl([['Base value','Number','Where the tests use it'],
  ['Player health','100','H (health bounds), I (potion heals 25), G04, G05 (HP after touch hits)'],
  ['Damage','10','C01-C03 (damage and crit), G01, G02 (hits to kill), G04, G05 (touch damage)'],
  ['Player movement speed','5','M01-M15 (velocity and diagonal rule), play-test AT-02'],
  ['Enemy health','30','G01-G03 (3 normal hits, or 2 with a crit), play-test AT-04'],
  ['Enemy movement speed','2.5','Play-test AT-03 (the player is twice as fast, so escaping beyond 9 units is possible and the enemy returns to Idle)']],
  [3.6*cm, 1.8*cm, W-5.4*cm]),
 P('Supporting values (also Inspector fields): detection range 6 (lose range 9), contact distance 0.8, hit cooldown 1 s, attack reach 1.5, attack cooldown 0.4 s, critical chance 15%, pickup range 0.6. The enemies are placed in the Unity scene (four in the supplied scene). The sword is drawn exactly as long as the attack reach, so a bigger reach gives a bigger sword. '
   'There is no armour, no damage boost and no enemy attack range or attack speed: they would only add rules without adding new kinds of test cases.'),
 Spacer(1, 4),
 H3('Scope'),
 tbl([['In scope (verified by automated tests)','Validated manually (play-testing)','Out of scope'],
  ['Engine-independent game rules in <font face="DVM">RogueMini.Core</font>: Vec2, MovementCalculator, Health, CombatSystem, AttackCooldown, LootTable, Inventory, EnemyBrain.',
   'Unity game scripts in the scene (input handling, sword animation, spawning, HUD) and the overall game feel.',
   'Art, audio, menus, saving, multiplayer, level generation beyond random placement, performance benchmarking, build/deployment to other platforms.']],
  [W/3]*3, zebra=False),
 Spacer(1, 4),
 P('<b>Quality requirements.</b> <i>Robustness:</i> wrong arguments are rejected with an exception instead of breaking the state. <i>Testability:</i> the rule code does not use UnityEngine and has no hidden randomness (random numbers are passed in). '
   '<i>Playability:</i> a new player understands the controls from the on-screen text.'),
 H2('2.2 Software Life Cycle'),
 P('I worked in small steps; every development level has a matching verification or validation activity, as the table shows.'),
 tbl([['Development level','Artefact','V&amp;V activity','Where reported'],
  ['User needs','Game concept, feature rules and quality requirements (2.1)','<b>Validation</b>: play-test scenarios AT-01...AT-09, short player survey','2.2.2, 4.1'],
  ['Specification','Rules, numeric parameters, FSM model of enemy AI','<b>Verification</b>: review of the specification for completeness and determinism; formal reasoning (3.1)','3.1, 4.1'],
  ['Architecture/design','Core/Game/Tests assemblies; FSM; injected randomness','Design review for testability; integration tests G01-G05','2.2.1, 4.1'],
  ['Implementation','C# classes (about 300 lines of rule code)','<b>Unit tests</b> (functional, structural), coverage measurement, seeded-fault experiment','3.2, 4.1-4.2'],
  ['Maintenance','Any later change','Regression: re-run all tests after every change; update traceability','3.4, 6']],
  [3.0*cm, 4.4*cm, W-10.4*cm, 3.0*cm]),
 Spacer(1, 4),
 P('I wrote the test cases from the rules <i>before</i> coding them and re-run the whole suite after every change (regression). Rule logic is tested automatically; manual effort (play-test) is used only for the Unity layer.'),
 H3('2.2.1 Architecture and design for testability'),
 P('The design aims at testability: rules are separate from Unity code (Partition), random numbers are passed in and Core has no UnityEngine reference (Restriction), wrong arguments throw (Sensitivity), enemy colour and HUD show what happens (Visibility).'),
 Spacer(1, 6), img(IMG('arch.png'), W*0.98), Paragraph('Figure 1 - Architecture: pure-C# rule assembly (unit-tested), Unity game scripts (play-tested) and the EditMode test assembly.', cap),
 H3('2.2.2 Validation activities'),
 P('Validation means checking the running game against what a player needs. Fun and clarity cannot be tested with a formula, so I use a play-test: one run by me and up to three other players who only get the on-screen text. '
   'For each scenario I note pass/fail, and afterwards each tester answers three questions (did you understand the controls? fun 1-5; difficulty 1-5).'),
 tbl([['ID','Scenario','Expected','V&amp;V','Principle (reason)','Quality','Result']] + [[a, b, c, 'Val', pr, q, (stat('PLAY:'+a) + ('<br/>' + esc(rn('PLAY:'+a)) if rn('PLAY:'+a) else '')) if rs('PLAY:'+a) else '<font color="#999999">not run</font>'] for a, b, c, pr, q in [
  ('AT-01','Start a run','Arena, player (green), 4 enemies (dark red) and HUD are visible; HUD text readable','<b>Visibility</b>: state is shown to the player','Usability'),
  ('AT-02','Move with WASD and arrows','Smooth movement; diagonal not faster; cannot leave arena','<b>Restriction</b>: arena bounds; <b>Sensitivity</b>: faults are seen at once','Correctness'),
  ('AT-03','Approach an enemy and let it touch you','Enemy turns orange (Chase) when the player comes within 6 units; a touch costs 10 HP and the next touch only after 1 s; if the player runs beyond 9 units the enemy turns dark red (Idle) again','<b>Visibility</b>: colour exposes the AI state','Correctness, usability'),
  ('AT-04','Fight an enemy (SPACE)','Enemy dies after 3 normal hits (2 if one is critical); message line shows damage; a critical hit occasionally shows "CRIT"; the sword slashes in a half circle in the walking direction and a fading see-through half circle shows the area that is hit. Setting Attack Reach on the Player in the Inspector to 3 makes the sword twice as long and enemies up to 3 units away (inside the arc) are hit; an enemy behind the player is missed','<b>Visibility</b>: events shown; <b>Feedback</b>: player sees the result of each action','Correctness'),
  ('AT-05','Collect loot','Coins and potions appear at the kill location; walking over them updates the HUD','<b>Visibility</b>: HUD counters','Usability'),
  ('AT-06','Use a potion (E)','HP rises by up to 25; potion count falls; refused at full HP','<b>Restriction</b>: no wasted or over-capped heal','Robustness'),
  ('AT-07','Die, then press R','"YOU DIED" shown; R starts a fresh run with a different layout','<b>Restriction</b>: permadeath ends the run; <b>Feedback</b>: restart','Safety (recovers to a consistent state)'),
  ('AT-08','Kill all enemies','"YOU WIN" shown; R starts a new run','<b>Visibility</b>: goal state shown','Usability'),
  ('AT-09','Unaided first play by another person','Tester can move, attack and understand the goal within about one minute','<b>Feedback</b>: real users correct the design; <b>Visibility</b>: on-screen help','Usability, reliability (repeated use)')]],
  [1.2*cm, 2.5*cm, 3.9*cm, 1.1*cm, 3.9*cm, 2.3*cm, W-14.9*cm]),
 P('These scenarios are <b>validation</b>: they check the game against what a player needs.', bodyL),
 Spacer(1, 4)]

# ---------- 3 Verification
A = OrderedDict()
for t in TC: A.setdefault(t['mod'], []).append(t)
st += [H1('3. VERIFICATION'),
 H2('3.1 Formal Verification'),
 P('I did not use heavy formal tools like theorem provers or model checkers. The rules are small, so I checked the important properties by reasoning (case analysis and induction) and then also by tests, so the two support each other (Redundancy).'),
 tbl([['Property','Argument (sketch)','Cross-checked by'],
  ['<b>P1</b> Health invariant: 0 &le; Current &le; Max','Constructor sets Current = Max &gt; 0. TakeDamage removes d = min(amount, Current), so 0 &le; Current - d &le; Current. Heal adds h = min(amount, Max - Current), so Current &le; Current + h &le; Max. Negative amounts are rejected, so no operation breaks the bounds. By induction over operations the invariant always holds.','H04, H09, H12, H15'],
  ['<b>P2</b> Died is raised exactly once','Died is raised only when a TakeDamage on a living entity (Current &gt; 0 before) leaves Current = 0. Afterwards IsDead is true, TakeDamage returns early and Heal returns early (no revival), so the condition cannot occur again.','H07, H10, H13'],
  ['<b>P3</b> Speed bound: |velocity| &le; speed','With keyboard input m is 0 (no key), 1 (one key) or &radic;2 (two keys). If m &le; 1 the result is m&middot;speed &le; speed. If m &gt; 1 the input is divided by m, so the result has magnitude exactly speed.','M01-M07'],
  ['<b>P4</b> Damage is never negative','A negative base is rejected. For base &ge; 0 the result is base or 2 &times; base, so it is &ge; 0; with base = 0 the result is 0 even on a critical hit.','C01-C04'],
  ['<b>P5</b> Loot table is a partition of [0,1)','The cut-offs 0.5 &lt; 0.8 split [0,1) into three disjoint intervals that cover it; probabilities 0.50, 0.30, 0.20 sum to 1. Values outside [0,1) throw.','L01-L09'],
  ['<b>P6</b> Enemy FSM is deterministic and complete','For every state and every input class exactly one guard holds (see 3.2.7), so exactly one transition fires. Dead has only a self-loop (absorbing). The constructor guarantees DetectionRange &gt; 0, so LoseRange (= 1.5 &times; DetectionRange) is larger and the hysteresis band is not empty.','E01-E15'],
  ['<b>P7</b> All states are reachable','Idle (initial) &rarr; Chase (T1) &rarr; Dead (T6); also Idle &rarr; Dead (T5).','E13, E09, E10']],
  [3.7*cm, W-6.7*cm, 3.0*cm]),
 H2('3.2 Testing'),
 P('Testing is the dynamic part of verification. Below I explain my plan (3.2.1), the faults I expect (3.2.2), how I labelled each test (3.2.3), the environment (3.2.4) and how I designed the functional, structural, model-based, integration and seeded-fault tests (3.2.5 to 3.2.9).'),
 H3('3.2.1 Strategy and test plan'),
 P('Each technique finds different faults, so I combined several, each for the part of the game where it fits:'),
 tbl([['Approach','Applied to','Why it fits (justification)'],
  ['<b>Functional (black-box)</b>: Category-Partition with catalog-based and pairwise testing; EP and BVA inside the frames','Health, Movement, Combat, Cooldown, Loot, Inventory','Rules are numeric with clear thresholds (loot cut-offs 0.5 and 0.8, potion cap 3, attack reach, critical doubling). Faults cluster at boundaries, so inputs just below, at and just above each boundary are tested. This is the Partition principle applied to the input domain.'],
  ['<b>Structural (white-box)</b>: control-flow graphs, basis paths, branch coverage','CalculateDamage, ComputeVelocity and all Core methods','Methods contain nested conditionals; CFGs show which paths exist, cyclomatic complexity gives the number of independent paths to cover, and branch coverage measures whether tests exercise every decision outcome.'],
  ['<b>Model-based</b>: finite state machine with transition coverage','EnemyBrain (enemy AI)','The AI is naturally a state machine with outputs on transitions. The FSM can be written before the code, checked for completeness and determinism, and every transition becomes a test.'],
  ['<b>Integration</b>','Combat + Health + Loot + Inventory + AI','Interfaces between modules (damage into health, death event into loot, health into AI) can hide faults even when units pass.'],
  ['<b>Regression</b>','Whole suite','The suite is fast, deterministic and engine-independent, so it can be re-run after every change.'],
  ['<b>Fault injection (mutation)</b>','Selected rule methods','Coverage shows what ran, not whether assertions would notice a fault. Twelve hand-made mutants check the sensitivity of the suite.'],
  ['<b>Validation by play-testing</b>','Unity game scripts, game feel','Cannot be judged by formulas; needs human observation (Section 2.2.2).']],
  [4.2*cm, 3.6*cm, W-7.8*cm]),
 Spacer(1, 4),
 P('<b>Analysis-and-testing plan</b>'),
 tbl([['Plan item','Content'],
  ['Items to be tested','Core assembly classes listed in 2.1'],
  ['Features not tested automatically','Rendering, input devices, HUD layout, audio, performance (validated by play-testing only)'],
  ['Activities','Test design from requirements; unit/integration tests; coverage measurement; seeded-fault experiment; play-testing; incident log'],
  ['Pass/fail criteria','Test case passes if actual result equals expected result. Release criterion: all 92 automated cases pass; branch coverage of Core is at least 90% (target 100%); every seeded mutant is killed or analysed; no open high-severity incident.'],
  ['Environment', esc(ENV_UNITY) + '; Unity Test Framework (NUnit), Edit Mode tests; Unity Code Coverage package; run on ' + esc(ENV_DATE) + '.']],
  [4.0*cm, W-4.0*cm]),
 H3('3.2.2 Fault model: which faults, which technique'),
 P('The table lists the faults I think could happen in this program and the technique I used against each.'),
 tbl([['Fault class','Example in CryptRunner (error -> fault -> failure)','Technique','Tests'],
  ['Boundary / relational-operator faults','Normalisation threshold shifted (<font face="DVM">mag &gt; 2</font> instead of <font face="DVM">mag &gt; 1</font>); loot cut-off off by one; range check exclusive -> input lost or wrong drop','BVA + seeded faults','M05-M07, L02-L05, C05, C06, C10, C11, E04, E07'],
  ['Invariant / state faults','No clamp -> negative HP; no dead check -> revival or Died raised twice; negative potion count','EP + invariant reasoning (P1, P2)','H07-H10, H12, H13, I06, I09'],
  ['Wrong arithmetic','Damage formula, crit multiplier, heal amount','Functional EP with hand-computed expected values','H04, H11, C01-C03'],
  ['Missing input validation (robustness)','Negative speed, damage or time step accepted','EP on invalid classes','H02, H03, H06, H14, M08, M13, C04, K07, K08, L07, L08, I10, E02, E14, C14'],
  ['State-transition faults','Wrong target state, missing transition, chase never ends, Dead can be left','Model-based: all-transitions coverage of the FSM','E01-E13, E15'],
  ['Control-flow faults','Wrong branch taken, wrong case in a switch','Structural: CFG, basis paths, branch coverage','all; Appendix A'],
  ['Accumulation / timing faults','Cooldown banks unused time','EP and BVA on time steps','K04-K06, G05'],
  ['Interface (integration) faults','Crit flag not reaching the damage rule; hit cooldown not applied (damage every frame); death not reaching the AI; potion and health out of step','Integration tests','G01-G05'],
  ['Needs / usability faults','Player does not understand controls or goal','<b>Validation</b>: play-testing','Play-test AT-01 to AT-09']],
  [3.3*cm, 6.0*cm, 3.7*cm, W-13.0*cm]),
 Spacer(1, 5),
 P('<b>Dependability.</b> Correctness is checked by tests and reasoning; reliability by loot-frequency checks over many random rolls; robustness by invalid-input and extreme-condition tests; safety is read as “never leave the program in a broken state” (HP out of bounds, reviving the dead).'),
 H3('3.2.3 How each test case is classified (verification or validation, principle, dependability)'),
 P('Besides the fault it targets, every test in Section 4 has three labels, so you can see what the test is <i>for</i>:'),
 *BL(['<b>V&amp;V activity.</b> All 92 automated tests are <b>verification</b> (code against a checkable rule). The nine play-test scenarios AT-01 to AT-09 are <b>validation</b>. A vague need such as “enemies notice the player” became the checkable rule “Idle becomes Chase at distance &le; 6”.',
      '<b>Engineering principle.</b> The main design principle the test supports (Partition, Restriction, Sensitivity, Redundancy, Visibility or Feedback). Many tests serve more than one; this is my own judgement.',
      '<b>Dependability property.</b> The one property the test mainly gives evidence for: correctness, reliability, robustness or safety.']),
 Spacer(1, 4),
 tbl([['Dependability property','Tests giving the main evidence'],
  ['<b>Correctness</b>', '%d: %s' % _ids(lambda t: t['dep'] == 'Correctness', 12)],
  ['<b>Reliability</b>', '%d: %s' % _ids(lambda t: t['dep'] == 'Reliability')],
  ['<b>Robustness</b>', '%d: %s' % _ids(lambda t: t['dep'] == 'Robustness', 12)],
  ['<b>Safety</b>', '%d: %s' % _ids(lambda t: t['dep'] == 'Safety', 12)]],
  [4.0*cm, W-4.0*cm]),
 P('<b>About the counts.</b> Reliability has few tests because it is a statistical property; I support it with L09, the determinism check E15 and repeated play-test runs. The tests also carry these labels as NUnit <font face="DVM">Category</font> attributes, so in the Test Runner I can run only, for example, the Robustness tests (Appendix B).'),
 H3('3.2.4 Test environment and execution'),
 P('The tests are Edit Mode tests (NUnit, Unity Test Framework). The rule code is in its own assembly <font face="DVM">RogueMini.Core</font> without engine references, and the test assembly <font face="DVM">RogueMini.Tests</font> uses it. '
   'I run them with <i>Window &gt; General &gt; Test Runner &gt; EditMode &gt; Run All</i>, and measure coverage with the Code Coverage package (assembly RogueMini.Core). Environment: ' + esc(ENV_UNITY) + '.'),
 H3('3.2.5 Functional test design'),
 P('The functional tests follow the <b>Category-Partition</b> method. For each unit I (1) list its parameters, (2) split each parameter into <i>categories</i> and each category into <i>choices</i> (classes of values), (3) mark constraints between choices, and (4) combine the remaining choices into test cases. '
   'Two markers reduce the number of combinations: an <b>[error]</b> choice is an invalid value and a <b>[single]</b> choice is a special value; both are tested in <i>one</i> test case only and are not combined with other choices. '
   'A <b>[if]</b> (property) constraint allows a choice only together with choices that have a given property. Test IDs show the module: H = Health, M = Movement, V = Vec2, C = Combat, K = Cooldown, L = Loot, I = Inventory, E = Enemy AI, G = Integration. '
   'I used exactly representable numbers (1.5, 6, 9) at boundaries to avoid rounding problems.'),
 P('<b>Test frames.</b> The table shows the frames for the units with more than one parameter or special cases. The right column shows which test realises each choice.'),
 tbl([['Unit','Categories and choices','Constraints','Tests'],
  ['<font face="DVM">CalculateDamage</font>',
   'Base damage: negative, zero, positive.<br/>Critical: no, yes.',
   'base negative [error]; base zero [single].<br/>Positive base: 2 critical choices, both tested.',
   'C04; C03.<br/>positive/no C01, positive/yes C02.'],
  ['<font face="DVM">IsInFront</font>',
   'Facing: zero vector, any other direction.<br/>Target direction: straight ahead, on the side edge, just behind the edge, straight behind, on the attacker.',
   'facing zero [error]; target on the attacker [single].<br/>Other target choices: all tested.',
   'C14; C13.<br/>ahead C09, side edge C10, just behind the edge C11, behind C12.'],
  ['<font face="DVM">UsePotion</font>',
   'Potions: none, at least one.<br/>Health: null, dead, full, missing less than 25, missing 25 or more.',
   'null health [error]; no potion [single]; dead [single]; full health [single].',
   'I10; I06; I09; I07; missing &lt; 25: I08; missing &ge; 25: I05.'],
  ['<font face="DVM">Collect</font>',
   'Item: none, coin, potion.<br/>Count: below cap, at cap.',
   'item none [single]. Count at cap only [if] the item is capped (potion); coins have no cap.',
   'I04; I01; I02 and I03 (potion below / at cap).'],
  ['<font face="DVM">LootTable.Roll</font>',
   'Roll: below 0, [0, 0.50), [0.50, 0.80), [0.80, 1), 1 or more.',
   'below 0 [error]; 1 or more [error].',
   'L07; None L01-L02; Coin L03-L04; Potion L05-L06; L08. Distribution: L09.'],
  ['<font face="DVM">TakeDamage</font> and <font face="DVM">Heal</font>',
   'Amount: negative, zero, normal, exactly current / missing, beyond current / missing.<br/>State: alive, dead.',
   'negative [error]; zero [single]; dead [single].',
   'Damage: H06; H05; H04; H07, H08; H09; H10. Heal: H14; H15 (full HP); H11; H12; H13.']],
  [2.7*cm, 5.9*cm, 4.6*cm, W-13.2*cm]),
 Spacer(1, 4),
 P('<b>Catalog-based testing.</b> Many units have the same kinds of inputs, so I used one small <i>catalog</i> of test conditions and applied it to every unit instead of inventing cases each time. '
   'Each catalog entry below was applied wherever a parameter of that kind exists, and the test IDs show where. The catalog also makes it easy to see when a unit is missing a case.'),
 tbl([['Catalog entry','Applied as','Tests'],
  ['Typical value','a normal valid input','H04, H11, C01, C02, I01, I02, I05, K02'],
  ['Zero','zero damage, zero base damage, zero speed; zero as an invalid size (error)','H05, C03, M09, C13; K07, H02, C14 [error]'],
  ['Negative value [error]','rejected with an exception (or returns false for a negative distance)','H03, H06, H14, C04, K08, L07, M08, C08, C14'],
  ['Just below / at / just above a threshold','loot cut-offs, attack reach, cooldown, heal and damage limits','L02-L06, C05, C06, C10, C11, K04, K05, H07, H08, H12, I08'],
  ['Beyond an upper limit or cap','overkill damage, over-heal, item caps, roll of 1.0, over-long time step','H09, H12, I03, L08, K06'],
  ['Nothing / empty / null','no item, no potion, null object','I04, I06, I10'],
  ['Terminal state','acting on a dead entity','H10, H13, I09, G03']],
  [4.2*cm, 6.8*cm, W-11.0*cm]),
 Spacer(1, 4),
 P('<b>Pairwise testing.</b> <font face="DVM">ComputeVelocity</font> has three independent parameters: horizontal key x and vertical key y (each -1, 0 or +1) and speed (5 or 10). '
   'Speed zero is a [single] choice (M09) and negative speed an [error] choice (M08), so they are tested once and left out of the combinations. Testing all valid combinations needs 3 x 3 x 2 = 18 cases. '
   'Pairwise testing only requires that every pair of values of any two parameters appears in at least one test: all nine (x, y) pairs, and both speeds with every x and every y. Nine tests do this:'),
 tbl([['Test','x','y','Speed','Test','x','y','Speed'],
  ['M01','0','0','5','M05','1','1','5'],
  ['M02','-1','0','5','M06','-1','-1','10'],
  ['M03','0','1','10','M07','-1','1','10'],
  ['M04','1','0','10','M14','0','-1','5'],
  ['M15','1','-1','5','','','','']],
  [1.6*cm, 1.4*cm, 1.4*cm, 1.8*cm, 1.6*cm, 1.4*cm, 1.4*cm, W-10.6*cm]),
 Spacer(1, 4),
 P('This halves the tests (9 instead of 18) and still covers every pair, so a fault that depends on one or two parameters is found. It can miss a fault that needs three parameters at once; I accept this because the speed only scales the result. '
   'The pairwise tests carry the NUnit category <font face="DVM">Pairwise</font>. For <font face="DVM">CalculateDamage</font>, pairwise testing is not needed: after the error and single choices only 2 combinations remain (normal and critical), so I test both.'),
 H3('3.2.6 Structural test design'),
 P('For the structural tests I drew a <b>control flow graph</b> for each method with branches. A condition like <font face="DVM">a &lt; 0 || b &lt; 0</font> counts as two predicates. V(G) = predicates + 1 is the number of basis paths, so I need one test per basis path. The aim is full statement and <b>branch</b> coverage.'),
 img(IMG('cfg_damage.png'), W*0.55), Paragraph('Figure 2 - CFG of <font face="DVM">CombatSystem.CalculateDamage</font>: N = 6 nodes, E = 7 edges, V(G) = 7 - 6 + 2 = 3 (predicates: base &lt; 0 and crit = 2, plus 1 = 3).', cap),
 tbl([['Basis path','Condition','Test(s)'],
  ['A-B-exit','baseDamage &lt; 0 &rarr; exception','C04'],
  ['A-C-E-exit','normal hit, no crit &rarr; base','C01'],
  ['A-C-D-exit','critical hit &rarr; 2 &times; base','C02, C03']], [4.2*cm, W-8.2*cm, 4.0*cm]),
 Spacer(1, 6),
 img(IMG('cfg_vel.png'), W*0.55), Paragraph('Figure 3 - CFG of <font face="DVM">MovementCalculator.ComputeVelocity</font>: N = 7, E = 8, V(G) = 8 - 7 + 2 = 3 (2 predicates plus 1).', cap),
 tbl([['Basis path','Condition','Test(s)'],
  ['A-B-exit','speed &lt; 0 &rarr; exception','M08'],
  ['A-C-E-G-exit','magnitude &le; 1 (no key or one key) &rarr; scaled input','M01-M04, M09, M14'],
  ['A-C-E-F-G-exit','magnitude &gt; 1 (two keys) &rarr; normalise first','M05-M07, M15']], [3.6*cm, W-9.6*cm, 6.0*cm]),
 Spacer(1, 6),
 P('<b>Cyclomatic complexity of the rule methods</b> (computed by hand with the predicate-plus-one rule):'),
 tbl([['Method','Predicates','V(G)','Method','Predicates','V(G)'],
  ['MovementCalculator.ComputeVelocity','2','3','Inventory.Collect (2 case labels + 1 if)','3','4'],
  ['MovementCalculator.ClampToBounds','2','3','Inventory.UsePotion','4','5'],
  ['Health constructor','1','2','LootTable.Roll','4','5'],
  ['Health.TakeDamage','3','4','AttackCooldown ctor / TryAttack / Tick','1 each','2 each'],
  ['Health.Heal','2','3','EnemyBrain constructor','1','2'],
  ['CombatSystem.CalculateDamage','2','3','<b>EnemyBrain.Update</b>','6','<b>7</b>'],
  ['CombatSystem.IsInRange','2','3','CombatSystem.IsInFront','3','4']],
  [4.4*cm, 2.0*cm, 1.3*cm, 5.3*cm, 2.0*cm, W-15.0*cm]),
 P('<b>EnemyBrain.Update</b> is the most complex method (V(G) = 7). Its structure is a state machine, so I test it through its state model (3.2.7): one test per transition instead of one per path.'),
 H3('3.2.7 Model-based test design: enemy AI as a finite state machine'),
 P('I modelled the enemy AI as a finite state machine whose output depends on the current state and the input: M = (Q, q0, &Sigma;, O, &delta;, &lambda;):'),
 tbl([['Component','Definition for EnemyBrain'],
  ['Q (states)','{Idle, Chase, Dead}'],
  ['q0 (initial state)','Idle'],
  ['Final (absorbing) state','Dead: no transition leaves it'],
  ['&Sigma; (input alphabet)','Pairs (c, a). Distance class c: <b>A</b> d &le; 6, <b>B</b> 6 &lt; d &le; 9, <b>C</b> d &gt; 9 (the thresholds are DetectionRange and LoseRange = 1.5 &times; DetectionRange). Alive flag a in {1, 0}. |&Sigma;| = 3 &times; 2 = 6 symbols.'],
  ['O (output alphabet)','{None, Move} = {None, MoveTowardPlayer}'],
  ['&delta;: Q &times; &Sigma; &rarr; Q','transition function (table below)'],
  ['&lambda;: Q &times; &Sigma; &rarr; O','output function']],
  [4.0*cm, W-4.0*cm]),
 Spacer(1, 4),
 P('<b>State-transition table</b> for alive = 1 (cell = <i>next state / output</i>). If alive = 0 every state goes to Dead with output None.'),
 tbl([['State','A: d &le; 6','B: 6 &lt; d &le; 9','C: d &gt; 9'],
  ['Idle','Chase / Move','Idle / None','Idle / None'],
  ['Chase','Chase / Move','Chase / Move','Idle / None'],
  ['Dead','Dead / None','Dead / None','Dead / None']],
  [2.0*cm, 4.6*cm, 4.6*cm, W-11.2*cm]),
 Spacer(1, 4),
 P('Two things follow from the table. <b>Hysteresis</b>: Idle becomes Chase at d &le; 6, but Chase only goes back to Idle at d &gt; 9, so an enemy on the border does not flicker. The enemy has no attack state: touch damage is decided outside the brain (distance &le; 0.8 and the hit cooldown), and the cooldown part is tested in G05.'),
 img(IMG('fsm.png'), W), Paragraph('Figure 4 - State-machine model of the enemy AI. Edge labels are guard / output; T5, T6 and T7 involve the alive flag.', cap),
 tbl([['Tr.','From','Guard (input condition)','Output','To','Test'],
  ['T1','Idle','alive and d &le; 6','MoveTowardPlayer','Chase','E03, E04 (boundary)'],
  ['T2','Idle','alive and d &gt; 6','None','Idle','E05'],
  ['T3','Chase','alive and d &gt; 9','None','Idle','E06, E07 (boundary)'],
  ['T4','Chase','alive and d &le; 9','MoveTowardPlayer','Chase','E08'],
  ['T5','Idle','not alive','None','Dead','E09'],
  ['T6','Chase','not alive','None','Dead','E10'],
  ['T7','Dead','any','None','Dead','E11']],
  [1.1*cm, 1.6*cm, 5.4*cm, 3.4*cm, 1.7*cm, W-13.2*cm]),
 Spacer(1, 4),
 P('<b>Coverage criterion:</b> all 3 states and all 7 transitions, boundary values at every guard (E04, E07), and two path tests (an input sequence with the expected output sequence):'),
 tbl([['Test','Input string w','Derivation (state, input) &rarr; next state / output','Output string','Final state'],
  ['E12 hysteresis','A B C B (d = 5, 8, 10, 8)','&delta;(Idle,A) = Chase / Move; &delta;(Chase,B) = Chase / Move; &delta;(Chase,C) = Idle / None; &delta;(Idle,B) = Idle / None','Move Move None None','Idle'],
  ['E13 encounter','C A A B C (A, a=0)','&delta;(Idle,C) = Idle / None; (Idle,A) = Chase / Move; (Chase,A) = Chase / Move; (Chase,B) = Chase / Move; (Chase,C) = Idle / None; (Idle,(A,a=0)) = Dead / None','None Move Move Move None None','Dead']],
  [2.2*cm, 3.0*cm, W-11.9*cm, 3.7*cm, 3.0*cm]),
 Spacer(1, 4),
 P('<b>Is the model correct?</b>'),
 *BL(['<b>Completeness and determinism.</b> For every state the distance classes A to C split the input space, and alive is checked first, so exactly one transition fires (test E15).',
      '<b>Path properties.</b> E12 (hysteresis) and E13 (a full encounter ending in Dead). All states can be reached from Idle (P7).',
      '<b>Program matches the model.</b> The only changing state of <font face="DVM">EnemyBrain</font> is its <font face="DVM">State</font> field, so the abstraction function is simply that field, and each <font face="DVM">Update</font> call is one transition. The helper <font face="DVM">BrainIn(state)</font> in the tests puts the real object in each state and checks it got there.']),
 H3('3.2.8 Integration and regression testing'),
 P('The five integration tests follow chains of modules: a kill chain (damage, health, death event, loot roll, inventory), the effect of a critical hit on the number of hits, health to AI (a dead enemy stops acting), a potion after a fight, and the hit cooldown spacing the touch damage. '
   'For regression I re-run the whole suite after every change to Core. It needs no scene or build, so it is quick.'),
 H3('3.2.9 Seeded-fault (mutation) experiment'),
 P('I made twelve mutants by hand, each a one-operator change in the rule code (for example “<font face="DVM">&lt;</font>” to “<font face="DVM">&lt;=</font>”). A mutant is <i>killed</i> if at least one test fails. A surviving mutant means a missing test or an equivalent mutant. '
   'Procedure: apply one change, run the suite, write down the failing IDs, undo it, repeat. This checks <b>Sensitivity</b> (does a small fault always fail a test?) and is a <b>Feedback</b> loop (a survivor leads to a new test).')]

# ---------- 4 Results
st += [H1('4. TEST RESULTS')]
if DRAFT:
    st += [Paragraph('<b>Status of results:</b> test cases and expected results are final. The column "Result" shows "not run" until the suite has been executed in Unity and the results have been entered into <font face="DVM">data/results.csv</font>. '
                     'Before submission this report must be rebuilt so that this notice disappears.', note)]
mods = list(A.keys())
techname = {'EP':'Equivalence partitioning','BVA':'Boundary value analysis','ST':'State-based (model-based)','INT':'Integration'}
st += [P('<b>Summary of results</b> (all automated cases; Sections 4.1 and 4.2 give the details).')]
rows = [['Module','Cases','Techniques','Passed','Failed','Not run']]
tp = tf = tn = 0
for mname in mods:
    items = A[mname]; techs = sorted({techname[x['tech']] for x in items})
    p = sum(1 for x in items if rs(x['id']).upper() in ('PASS','P')); f = sum(1 for x in items if rs(x['id']).upper() in ('FAIL','F'))
    rows.append([mname, len(items), ', '.join(techs), p, f, len(items)-p-f]); tp += p; tf += f; tn += len(items)-p-f
rows.append(['<b>Total</b>', '<b>%d</b>' % len(TC), '', '<b>%d</b>' % tp, '<b>%d</b>' % tf, '<b>%d</b>' % tn])
st += [tbl(rows, [3.0*cm, 1.4*cm, W-11.2*cm, 2.0*cm, 2.0*cm, 2.8*cm]), Spacer(1, 4),
 P('Counts by technique: ' + ', '.join('%s: %d' % (techname[k], v) for k, v in sorted(Counter(t['tech'] for t in TC).items())) +
   '. Branch outcomes targeted by design: ' + str(len(AN['rows'])) + ' (all covered, see Appendix A).')]
def casetable(mname):
    rows = [['ID','Test case: input &rarr; expected result','Targeted fault / property','Main principle','Dep.','Result']]
    for x in A[mname]:
        r = stat(x['id']); n = rn(x['id'])
        case = '<b>%s</b><br/>In: %s<br/>Exp: %s' % (esc(x['desc']), esc(x['inp']), esc(x['exp']))
        rows.append([x['id'], case, x.get('target', ''), x.get('prin', '').split(' (')[0].split(':')[0], x.get('dep', ''), r + ('<br/>' + esc(n) if n else '')])
    return tbl(rows, [1.0*cm, 6.2*cm, 3.6*cm, 2.6*cm, 1.9*cm, W-15.3*cm])
st += [H2('4.1 Functional Testing'),
 P('Each case has an ID, an objective, the input, the expected result (taken from the requirement, not from the code) and the <b>fault or property it targets</b> (Section 3.2.2; P1-P7 are in Section 3.1). '
   'CP/EP = category-partition / equivalence partitioning, BVA = boundary value analysis, ST = state-based, INT = integration. “Result” is the verdict from the Unity Test Runner. Every test checks the returned value <i>and</i> the resulting state, so a fault fails every time (Sensitivity). The labels are explained in Section 3.2.3.')]
titles = {'Health':'Health System','Movement':'Player Movement','Vec2':'Vec2','Combat':'Combat','Cooldown':'Attack cooldown','Loot':'Loot table','Inventory':'Inventory and Potions','EnemyAI':'Enemy AI','Integration':'Integration'}
for mname in ['Health','Movement','Vec2','Combat','Cooldown','Loot','Inventory','Integration']:
    st += [H3(titles[mname]), casetable(mname), Spacer(1, 5)]
st += [H3('Model-based test results (Enemy AI)'),
 P('Designed coverage: 7 of 7 transitions (T1-T7), 3 of 3 states, boundary cases E04 and E07, path tests E12-E13 and the determinism check E15.'),
 casetable('EnemyAI'), Spacer(1, 4),
 H3('Validation (play-test) results'),
 P('The scenario results are shown in Section 2.2.2. Player survey (tester aliases only):'),
 tbl([['Tester','Understood controls unaided?','Fun (1-5)','Difficulty (1-5)','Comment']] +
     [[str(i)] + ([c.strip() for c in rn('PLAYER:%d' % i).split(';')] + ['', '', '', ''])[:4] for i in (1, 2, 3)],
     [1.6*cm, 4.0*cm, 2.2*cm, 2.8*cm, W-10.6*cm]),
 Spacer(1, 4),
 H2('4.2 Structural Testing'),
 H3('Coverage'),
 P('By design every branch outcome (' + str(len(AN['rows'])) + ' in total) is hit by at least one test (Appendix A). The real coverage from the Unity Code Coverage package for the Core assembly is:'),
 tbl([['Class','Line coverage','Branch coverage']] + [[k, val('COV:%s:line' % k), val('COV:%s:branch' % k)] for k in ('Health','MovementCalculator','CombatSystem','AttackCooldown','LootTable','Inventory','EnemyBrain','Vec2')],
     [5.0*cm, 3.5*cm, 3.5*cm]),
 P('100% statement coverage means every statement ran once, 100% branch coverage means every decision went both ways. Neither proves there are no faults (see the seeded-fault results). I did not measure coverage of the Unity game scripts on purpose.'),
 H3('Seeded-fault (mutation) results')]
mrows = [['Mutant','Location','Change','Tests expected to fail*','Actual','Killed?']]
for mid, where, desc, killed in AN['mut']:
    mrows.append([mid, esc(where), esc(desc), ', '.join(killed), esc(rn('MUT:%s' % mid)) or '-', rs('MUT:%s' % mid) or 'not run'])
st += [tbl(mrows, [2.0*cm, 3.6*cm, 4.4*cm, 2.6*cm, 2.6*cm, W-15.2*cm]),
 P('*Predicted from a design-time model of the logic (a reference implementation used to check expected values and traceability). Predictions are not results; the "Actual" column is filled from the real run in Unity. '
   'If the actual tests that fail differ from the prediction, the difference is analysed in Section 5.')]

# ---------- 5 incidents
st += [H1('5. TEST INSTANCES'), H2('5.1 Resolved Test Incidents'),
 P('The first three items I found by review and while designing the tests, <i>before</i> running the suite. Writing tests early exposed problems in the design. Any further failure from the real run is added below.'),
 tbl([['ID','Finding','Cause','Resolution','Verified by'],
  ['INC-01','Loot roll could crash','Unity\'s <font face="DVM">Random.value</font> may return exactly 1.0, but the loot table domain is [0,1)','Game code uses <font face="DVM">System.Random.NextDouble()</font>, which never returns 1.0; behaviour at 1.0 is documented and tested','L08'],
  ['INC-02','Restart would fail in the Editor','Reloading a scene by name or index requires the scene to be in the Build Settings scene list','The project lists the scene in File &gt; Build Profiles &gt; Scene List, so R reloads it with <font face="DVM">SceneManager.LoadScene</font> and every object starts fresh','AT-07'],
  ['INC-03','Input calls throw on new Unity projects','Unity 6 templates default to the new Input System, in which the simple <font face="DVM">Input.GetKey</font> calls are disabled','The supplied project sets Active Input Handling to the old Input Manager in its Project Settings, so the simple key code works and no extra package is needed','AT-02']] +
  [['INC-%02d' % (4 + i), esc(rn('INC:%d' % i)) or '-', '', esc(rs('INC:%d' % i)) or '', ''] for i in range(1, 2) if rn('INC:%d' % i)],
  [1.4*cm, 3.2*cm, 4.6*cm, 5.2*cm, W-14.4*cm]),
 H2('5.2 Unresolved Test Incidents'),
 tbl([['ID','Limitation','Impact','Planned action'],
  ['UL-01','Unity game scripts (input, spawning, HUD) have no automated tests','Defects there are only found by play-testing','Add Play Mode tests (Recommendation 1)'],
  ['UL-02','Enemies can overlap; no pathfinding or wall collision beyond arena clamp','Cosmetic; stacked enemies touch the player together','Add separation steering later'],
  ['UL-03','Player attack hits all enemies in the sword arc','Game-balance choice not yet validated with many players','Collect more play-test data'],
  ['UL-04','Validation sample is small (author plus a few testers)','Limited statistical weight','Larger sample in future iterations'],
  ['UL-05','Coverage measured only for the Core assembly','Game script coverage unknown','Include the game scripts once Play Mode tests exist'],
  ['UL-06','Mutation testing performed by hand on 12 mutants','Mutation score is indicative only','Automate with Stryker.NET (Recommendation 3)']],
  [1.4*cm, 6.0*cm, 5.0*cm, W-12.4*cm])]

# ---------- 6 Recommendations
st += [H1('6. RECOMMENDATIONS'),
 *BL(['<b>R1 - Play Mode tests</b> for the Unity game scripts (enemy colour, pickups collected once, restart). This closes UL-01.',
      '<b>R2 - Run the tests automatically</b> on every push (for example GitHub Actions with GameCI), with a coverage limit on Core (&ge; 90% branch).',
      '<b>R3 - Automatic mutation testing</b> with Stryker.NET instead of my hand-made mutants.',
      '<b>R4 - Property-based tests</b> (for example FsCheck) for P1-P5: HP within bounds, |velocity| &le; speed, damage &ge; 1, loot probabilities.',
      '<b>R5 - Reproducible runs:</b> show and log the random seed so a bug seen in play can be replayed as a test.',
      '<b>R6 - Tuning values in data files</b> (ScriptableObjects or JSON), with tests that check them (detection range &gt; contact distance, loot probabilities sum to 1).',
      '<b>R7 - Static analysis</b> (Roslyn analyzers, warnings as errors in Core).',
      '<b>R8 - More players</b> in the play-test, recording completion rate and time to first kill, to balance damage, enemy count and loot.',
      '<b>R9 - Process for new features:</b> write the FSM or boundary table first, then tests, then update the traceability matrix.']),
 H3('Concluding remarks'),
 P('I designed CryptRunner so that its rules can be verified without the engine. I combined category-partition, catalog-based and pairwise functional tests, structural tests (CFG, basis paths, branch coverage), model-based tests (FSM), integration, regression and seeded faults in 92 automated tests, '
   'plus some reasoning about key properties and a play-test for the Unity layer. Sections 4 and 5 show the evidence. Testing can show that faults exist but not that there are none, so the limits are listed in 5.2.'),
 H1('REFERENCES'),
 *[Paragraph(r, S('ref', fontSize=8.2, leading=11, leftIndent=14, firstLineIndent=-14, spaceAfter=3)) for r in [
  '[1] SEN4013 Software Verification and Validation, course slides.',
  '[2] M. Pezz&egrave; and M. Young, <i>Software Testing and Analysis: Process, Principles, and Techniques</i>, Wiley, 2008.',
  '[3] T. J. McCabe, "A Complexity Measure", IEEE Transactions on Software Engineering, SE-2(4), 1976.',
  '[4] Unity Technologies, Unity Manual: Unity Test Framework; Edit mode and Play mode tests; Code Coverage package (Unity 6 documentation), docs.unity3d.com.',
  '[5] NUnit documentation, nunit.org.']]]

# ---------- Appendix A
st += [H1('Appendix A - Branch-level traceability (design-level)'),
 P('Each decision outcome of the Core methods and the tests that hit it (made from a reference model of the code, so the measured coverage in 4.2 is the number that counts). T = condition true, F = false. The two conditions of IsInRange (R1, R2) and the three conditions of IsInFront (F1, F2, F3) are listed separately; the two bounds of LootTable.Roll (below 0, 1 or more) are one decision (L1) and are separated by the tests L07 and L08.')]
byb = OrderedDict()
for b, v, ids in AN['rows']:
    byb.setdefault(b, {})[v] = ids
def shortids(ids): return ', '.join(ids[:5]) + (' (+%d)' % (len(ids) - 5) if len(ids) > 5 else '')
rows = [['Branch','T covered by','F covered by']]
for b, d in byb.items():
    rows.append([esc(b), shortids(d.get(True, d.get('true', []))), shortids(d.get(False, d.get('false', [])))])
st += [tbl(rows, [4.6*cm, (W-4.6*cm)/2, (W-4.6*cm)/2])]

# ---------- Appendix B
st += [H1('Appendix B - How to reproduce'),
 P('Source layout, all under <font face="DVM">Assets/CryptRunner</font>: <font face="DVM">Scripts/Core</font> (rule code in sub-folders Maths, Movement, Health, Combat, Loot, Inventory, AI; assembly RogueMini.Core), <font face="DVM">Scripts/Game</font> (the eight game scripts GameManager, PlayerMovement, PlayerCombat, PlayerStats, Sword, Enemy, Pickup and GameHUD), <font face="DVM">Scenes</font> (the scene CryptRunner.unity with every object already placed), <font face="DVM">Prefabs</font> (Coin, Potion), <font face="DVM">Art</font> (four simple sprites), <font face="DVM">Editor</font> (opens the scene when the project is first opened) and <font face="DVM">Tests/EditMode</font> (NUnit tests, assembly RogueMini.Tests).'),
 *BL(['Unity Hub &gt; Add &gt; Add project from disk &gt; select the folder <font face="DVM">CryptRunner</font>, then open it with Unity 6000.0.23f1. No package has to be imported.',
      'The scene CryptRunner opens by itself (otherwise double-click <font face="DVM">Assets/CryptRunner/Scenes/CryptRunner.unity</font>). Press Play. Select the Player object to change Attack Reach in the Inspector and see the sword resize, also without playing.',
      'Window &gt; General &gt; Test Runner &gt; EditMode &gt; Run All (expect 92 tests).',
      'Coverage (optional, the only step that downloads a package): Window &gt; Package Manager: install <i>Code Coverage</i>; Window &gt; Analysis &gt; Code Coverage: enable coverage, include assembly RogueMini.Core, generate the HTML report, then run the EditMode tests again.',
      'Filtering by label: in the Test Runner use the Category filter (for example Robustness, Safety, Sensitivity, Restriction, Partition, Visibility, Redundancy, Feedback, Verification, Pairwise) to run only the tests that give evidence for one property or principle.',
      'Optional command line: <font face="DVM">Unity -runTests -batchmode -projectPath &lt;path&gt; -testPlatform EditMode -testResults results.xml</font>.'], numbered=True)]

doc.multiBuild(st)
print('built', OUT, '| draft' if DRAFT else '| final')
