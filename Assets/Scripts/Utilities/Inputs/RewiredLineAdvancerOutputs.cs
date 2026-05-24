using System.Threading;
using Helpers.Events;
using Helpers.Events.Dialog;
using MoreMountains.Tools;
using Rewired;
using TMPro;
using UnityEngine;
using Yarn.Markup;
using Yarn.Unity;

#if USE_TMP
using TMPro;
#else
#endif

namespace Utilities.Inputs
{
    public class RewiredLineAdvancerOutputs : MonoBehaviour, MMEventListener<PlayerDeathEvent>, IActionMarkupHandler,
        MMEventListener<SetDialogueCancelEnabledEvent>
    {
        public enum LineAdvancerInputActions
        {
            HurryUpLine,
            NextLine,
            CancelDialogue
        }

        [SerializeField] bool disableNextLine;

        [SerializeField] LineAdvancer lineAdvancer;

        [SerializeField] bool disableCancelDialogue;

        /// <summary>
        ///     The dialogue presenter whose typewriter we register with to track
        ///     line completion. Assign the same presenter the LineAdvancer uses.
        /// </summary>
        [SerializeField] DialoguePresenterBase presenter;

        [HideInInspector] public bool hurryUpLine;
        [HideInInspector] public bool nextLine;
        [HideInInspector] public bool cancelDialogue;
        [HideInInspector] public bool optionHurryUp;

        bool _isPlayerDead;

        bool _isPlayerDeniedCancel;
        bool _lineFinished;
        bool _cancelRequested;

        Player _rewiredPlayer;

        void Start()
        {
            _rewiredPlayer = ReInput.players.GetPlayer(0);

            // Register ourselves as an action markup handler on the presenter's
            // typewriter so we receive OnLineDisplayComplete callbacks — this is
            // the same mechanism the LineAdvancer uses internally.
            if (presenter != null && presenter.Typewriter != null) presenter.Typewriter.ActionMarkupHandlers.Add(this);

            _isPlayerDeniedCancel = false;
        }


        void Update()
        {
            if (_rewiredPlayer == null || _isPlayerDead) return;

            hurryUpLine = _rewiredPlayer.GetButtonDown("HurryUpLine");
            nextLine = _rewiredPlayer.GetButtonDown("NextLine");
            optionHurryUp = _rewiredPlayer.GetButtonDown("OptionHurryUp");
            if (!disableCancelDialogue)
                cancelDialogue = _rewiredPlayer.GetButtonDown("CancelDialogue");

            if (lineAdvancer == null)
            {
                Debug.Log("LineAdvancer reference not set on RewiredLineAdvancerOutputs.", this);
                return;
            }

            if (hurryUpLine)
                lineAdvancer.RequestLineHurryUp();

            // Only allow advancing to the next line after the current line
            // has finished displaying (typewriter complete).
            if (nextLine && !disableNextLine && _lineFinished)
            {
                _lineFinished = false;
                lineAdvancer.RequestNextLine();
            }

            if (optionHurryUp)
                lineAdvancer.RequestOptionHurryUp();

            if (cancelDialogue && !_isPlayerDeniedCancel && !_cancelRequested)
            {
                _cancelRequested = true;
                lineAdvancer.RequestDialogueCancellation();
            }
        }

        // ── Existing helpers ─────────────────────────────────────────────

        void OnEnable()
        {
            this.MMEventStartListening<PlayerDeathEvent>();
            this.MMEventStartListening<SetDialogueCancelEnabledEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<PlayerDeathEvent>();
            this.MMEventStopListening<SetDialogueCancelEnabledEvent>();
        }

        // ── IActionMarkupHandler implementation ──────────────────────────

        public void OnPrepareForLine(MarkupParseResult line, TMP_Text text)
        {
            _lineFinished = false;
            _cancelRequested = false;
        }

        public void OnLineDisplayBegin(MarkupParseResult line, TMP_Text text)
        {
        }


        public YarnTask OnCharacterWillAppear(int currentCharacterIndex, MarkupParseResult line,
            CancellationToken cancellationToken)
        {
            return YarnTask.CompletedTask;
        }

        public void OnLineDisplayComplete()
        {
            // The typewriter has finished — allow the player to advance.
            _lineFinished = true;
        }

        public void OnLineWillDismiss()
        {
        }

        public void OnMMEvent(PlayerDeathEvent eventType)
        {
            _isPlayerDead = true;
        }
        public void OnMMEvent(SetDialogueCancelEnabledEvent eventType)
        {
            _isPlayerDeniedCancel = !eventType.Enabled;
        }

        public bool GetButtonInput(LineAdvancerInputActions input)
        {
            switch (input)
            {
                case LineAdvancerInputActions.CancelDialogue:
                    return cancelDialogue;
                case LineAdvancerInputActions.HurryUpLine:
                    return hurryUpLine;
                case LineAdvancerInputActions.NextLine:
                    return nextLine;
                default:
                    return false;
            }
        }
    }
}
