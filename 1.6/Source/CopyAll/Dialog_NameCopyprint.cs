using RimWorld;
using System;
using UnityEngine;
using Verse;

namespace Copyprint
{
    public class Dialog_NameCopyprint : Window
    {
        private Copyprint _copyprint;
        private string curName;
        private const int MaxNameLength = 24;

        public Dialog_NameCopyprint(Copyprint copyprint)
        {
            _copyprint = copyprint;
            curName = copyprint.name;
            doCloseX = true;
            closeOnClickedOutside = true;
            absorbInputAroundWindow = true;
        }

        public override Vector2 InitialSize => new Vector2(280f, 175f);

        public override void DoWindowContents(Rect inRect)
        {
            Text.Font = GameFont.Small;
            bool enterPressed = false;
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return)
            {
                enterPressed = true;
                Event.current.Use();
            }

            Rect rect = new Rect(inRect.x, inRect.y, inRect.width, 35f);
            string newName = Widgets.TextField(rect, curName);
            if (newName.Length <= MaxNameLength)
                curName = newName;

            if (Widgets.ButtonText(new Rect(15f, inRect.height - 35f, inRect.width - 15f - 15f, 35f), "OK") || enterPressed)
            {
                AcceptanceReport nameValid = NameIsValid(curName);
                if (!nameValid.Accepted)
                {
                    Messages.Message(nameValid.Reason, MessageTypeDefOf.RejectInput, false);
                }
                else
                {
                    SetName(curName);
                    Close();
                }
            }
        }

        private AcceptanceReport NameIsValid(string newName)
        {
            // always ok if we didn't change anything
            if (newName == _copyprint.name)
                return true;

            // otherwise check for used symbols and uniqueness
            AcceptanceReport validName = Copyprint.IsValidCopyprintName(newName);
            if (!validName.Accepted)
                return validName;

            // finally, if we're renaming an already exported copyprint, check if the new name doesn't already exist
            if (_copyprint.exported && !Controller.TryRenameFile(_copyprint, newName))
                return new AcceptanceReport("Nuka.Copyprints.ExportedCopyprintWithThatNameAlreadyExists".Translate(newName));

            // if all checks are passed, return true.
            return true;
        }

        private void SetName(string name)
        {
            _copyprint.name = name;
        }
    }
}