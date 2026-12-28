import '../hub-motion.css';
import '../hub-studio.css';
import { accountApiConfig } from '@/lib/access-api';
import { ConnectedWorkspacePage } from '../hub-connected-page';
import { DemoWorkspacePage } from '../demo-workspace-page';

export const dynamic = 'force-dynamic';

export default function ManagementPage() {
  return accountApiConfig ? <ConnectedWorkspacePage workspace="management" /> : <DemoWorkspacePage role="admin" />;
}
